using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ClassicalMusicMod.Common.Data;
using Microsoft.Xna.Framework.Audio;
using Newtonsoft.Json;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace ClassicalMusicMod.Common.Systems
{
    public class MusicReplacementSystem : ModSystem
    {
        public const string ConfigFileName = "ClassicalMusicMod_TrackMapping.json";

        private static string ConfigPath =>
            Path.Combine(Main.SavePath, "ModConfigs", ConfigFileName);

        private TrackMappingConfig _config;

        private readonly Dictionary<short, IAudioTrack> _swappedTracks = new();
        private FieldInfo _audioTracksField;

        public override void Load()
        {
            if (Main.dedServ)
                return;

            _config = LoadOrCreateConfig();
        }

        public override void PostSetupContent()
        {
            ApplyAllTracks();
        }

        public override void OnWorldUnload()
        {
            ApplyAllTracks();
        }

        private void ApplyAllTracks()
        {
            if (Main.dedServ || _config == null)
                return;

            foreach (TrackMappingEntry entry in _config.Tracks)
            {
                if (!entry.Enabled || string.IsNullOrWhiteSpace(entry.File))
                    continue;

                if (!TrackCatalog.Definitions.TryGetValue(entry.Key, out short vanillaMusicId))
                {
                    Mod.Logger.Warn($"[ClassicalMusicMod] Unknown track key '{entry.Key}' in {ConfigFileName} - skipping. " +
                        "Check for typos, or see TrackCatalog in the mod source for valid keys.");
                    continue;
                }

                string assetPath = "Assets/Music/" + entry.File;

                try
                {
                    ReplaceVanillaTrackDirectly(vanillaMusicId, assetPath, entry.Key);
                }
                catch (Exception ex)
                {
                    Mod.Logger.Error($"[ClassicalMusicMod] Failed to replace '{entry.Key}' (file '{entry.File}') - " +
                        "vanilla music will play for this slot instead, other tracks are unaffected. Error details:", ex);
                }
            }
        }

        public override void Unload()
        {
            foreach (IAudioTrack track in _swappedTracks.Values)
            {
                try
                {
                    track?.Dispose();
                }
                catch (Exception ex)
                {
                    Mod.Logger.Warn("[ClassicalMusicMod] Error disposing a track during unload: " + ex);
                }
            }

            _swappedTracks.Clear();
            _audioTracksField = null;
            _config = null;
        }

        public override void PostUpdateTime()
        {
            if (Main.dedServ || _swappedTracks.Count == 0 || _audioTracksField == null)
                return;

            if (Main.audioSystem is not LegacyAudioSystem legacyAudioSystem)
                return;

            if (_audioTracksField.GetValue(legacyAudioSystem) is not IAudioTrack[] tracks)
                return;

            if (Main.gameMenu)
            {
                try
                {
                    short intendedMusic = (short)MenuLoader.CurrentMenu.Music;

                    if (_swappedTracks.ContainsKey(intendedMusic))
                        Main.curMusic = intendedMusic;
                }
                catch
                {
                }
            }

            foreach (KeyValuePair<short, IAudioTrack> pair in _swappedTracks)
            {
                short vanillaMusicId = pair.Key;
                IAudioTrack ourTrack = pair.Value;

                if (vanillaMusicId < 0 || vanillaMusicId >= tracks.Length)
                    continue;

                if (Main.curMusic == vanillaMusicId && !ReferenceEquals(tracks[vanillaMusicId], ourTrack))
                {
                    try
                    {
                        tracks[vanillaMusicId] = ourTrack;
                        ourTrack.Play();
                    }
                    catch
                    {
                        // If this fails one frame, it'll simply try again next frame.
                    }
                }
            }
        }

        private void ReplaceVanillaTrackDirectly(short vanillaMusicId, string assetPath, string keyForLogging)
        {
            if (Main.audioSystem is not LegacyAudioSystem legacyAudioSystem)
            {
                Mod.Logger.Warn($"[ClassicalMusicMod] Could not replace '{keyForLogging}': audio system unavailable.");
                return;
            }

            int customSlot = MusicLoader.GetMusicSlot(Mod, assetPath);
            if (customSlot <= 0)
            {
                Mod.Logger.Warn($"[ClassicalMusicMod] Could not find music file for '{keyForLogging}' at " +
                    $"'{assetPath}'. Check that the .ogg/.mp3/.wav file exists under Assets/Music and that the " +
                    "filename in your JSON config matches exactly (no extension).");
                return;
            }

            IAudioTrack customTrack;

            try
            {
                customTrack = LoadIndependentAudioTrack(assetPath);
            }
            catch (Exception ex)
            {
                Mod.Logger.Warn($"[ClassicalMusicMod] Independent load failed for '{keyForLogging}', " +
                    "falling back to a shared track instance (may not play correctly). Error details: " + ex);
                customTrack = MusicLoader.GetMusic(Mod, assetPath);
            }

            if (customTrack == null)
            {
                Mod.Logger.Warn($"[ClassicalMusicMod] Music file for '{keyForLogging}' was found but failed to load.");
                return;
            }

            _audioTracksField ??= typeof(LegacyAudioSystem).GetField("AudioTracks",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            FieldInfo field = _audioTracksField;

            if (field == null)
            {
                Mod.Logger.Warn("[ClassicalMusicMod] Could not locate the internal AudioTracks field on " +
                    "LegacyAudioSystem - this tModLoader version may have changed internally. " +
                    $"'{keyForLogging}' will keep playing the vanilla track.");
                return;
            }

            if (field.GetValue(legacyAudioSystem) is not IAudioTrack[] tracks || vanillaMusicId >= tracks.Length)
            {
                Mod.Logger.Warn($"[ClassicalMusicMod] AudioTracks array was in an unexpected state - " +
                    $"'{keyForLogging}' was not replaced.");
                return;
            }

            IAudioTrack oldTrack = tracks[vanillaMusicId];
            tracks[vanillaMusicId] = customTrack;
            _swappedTracks[vanillaMusicId] = customTrack;

            if (Main.curMusic == vanillaMusicId)
            {
                IAudioTrack trackToStop = oldTrack;
                IAudioTrack trackToPlay = customTrack;

                try
                {
                    trackToStop?.Stop(AudioStopOptions.Immediate);
                    trackToPlay.Play();
                }
                catch (System.Threading.ThreadStateException)
                {
                    try
                    {
                        Main.RunOnMainThread(() => {
                            trackToStop?.Stop(AudioStopOptions.Immediate);
                            trackToPlay.Play();
                        }).GetAwaiter().GetResult();
                    }
                    catch (Exception ex)
                    {
                        Mod.Logger.Warn($"[ClassicalMusicMod] Could not force an immediate handoff for " +
                            $"'{keyForLogging}' - it should still pick up correctly the next time this screen " +
                            "is reached fresh (e.g. after a restart). Error details: " + ex);
                    }
                }
                catch (Exception ex)
                {
                    Mod.Logger.Warn($"[ClassicalMusicMod] Could not force an immediate handoff for " +
                        $"'{keyForLogging}' - it should still pick up correctly the next time this screen " +
                        "is reached fresh (e.g. after a restart). Error details: " + ex);
                }
            }
        }

        private IAudioTrack LoadIndependentAudioTrack(string assetPath)
        {
            string fullKey = $"{Mod.Name}/{assetPath}";

            foreach (string ext in new[] { ".ogg", ".mp3", ".wav" })
            {
                byte[] data;

                try
                {
                    using Stream archiveStream = ModContent.OpenRead($"tmod:{fullKey}{ext}", newFileStream: true);
                    using var buffer = new MemoryStream();
                    archiveStream.CopyTo(buffer);
                    data = buffer.ToArray();
                }
                catch (IOException)
                {
                    continue; 
                }

                var memoryStream = new MemoryStream(data);

                return ext switch
                {
                    ".ogg" => new OGGAudioTrack(memoryStream),
                    ".mp3" => new MP3AudioTrack(memoryStream),
                    ".wav" => new WAVAudioTrack(memoryStream),
                    _ => null
                };
            }

            return null;
        }

        private TrackMappingConfig LoadOrCreateConfig()
        {
            string path = ConfigPath;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));

                if (!File.Exists(path))
                {
                    TrackMappingConfig defaultConfig = LoadBundledDefaultConfig() ?? BuildEmptyDefaultConfig();
                    File.WriteAllText(path, JsonConvert.SerializeObject(defaultConfig, Formatting.Indented));
                    Mod.Logger.Info($"[ClassicalMusicMod] Created default config at {path}. " +
                        "Edit it and reload the mod (or restart) to hear your music.");
                    return defaultConfig;
                }

                string json = File.ReadAllText(path);
                TrackMappingConfig loaded = JsonConvert.DeserializeObject<TrackMappingConfig>(json);

                if (loaded?.Tracks == null)
                {
                    Mod.Logger.Warn($"[ClassicalMusicMod] {ConfigFileName} was empty or invalid JSON - using vanilla music only.");
                    return BuildEmptyDefaultConfig();
                }

                return loaded;
            }
            catch (Exception ex)
            {
                Mod.Logger.Error($"[ClassicalMusicMod] Failed to read or create {ConfigFileName} - " +
                    "using vanilla music only. Error details:", ex);
                return BuildEmptyDefaultConfig();
            }
        }
        private TrackMappingConfig LoadBundledDefaultConfig()
        {
            try
            {
                using Stream stream = ModContent.OpenRead($"tmod:{Mod.Name}/Assets/DefaultTrackMapping.json", newFileStream: true);
                using var reader = new StreamReader(stream);
                string json = reader.ReadToEnd();
                TrackMappingConfig config = JsonConvert.DeserializeObject<TrackMappingConfig>(json);
                return config?.Tracks != null ? config : null;
            }
            catch
            {
                return null; // no bundled default shipped with this build. caller falls back
            }
        }

        private static TrackMappingConfig BuildEmptyDefaultConfig()
        {
            var config = new TrackMappingConfig();

            foreach (string key in TrackCatalog.Definitions.Keys)
            {
                config.Tracks.Add(new TrackMappingEntry
                {
                    Key = key,
                    File = "",
                    Enabled = false
                });
            }

            return config;
        }
    }
}