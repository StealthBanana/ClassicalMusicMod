using System;
using System.Collections.Generic;
using System.IO;
using ClassicalMusicMod.Common.Configs;
using ClassicalMusicMod.Common.Data;
using Newtonsoft.Json;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace ClassicalMusicMod.Common.Systems
{
	/// <summary>
	/// Version 1.0.x saved settings in a hand-edited file, ModConfigs/ClassicalMusicMod_TrackMapping.json.
	/// Version 1.1 uses tModLoader's normal config system instead (ModConfigs/ClassicalMusicMod_MusicConfig.json,
	/// editable in-game).
	/// <para/>
	/// The first time v1.1+ loads, this copies the player's old choices into the new config, saves it, and renames
	/// the old file to "...TrackMapping.json.old" so the import never runs twice. If anything goes wrong it logs
	/// a warning and leaves the old file alone. It never stops the mod from loading.
	/// </summary>
	public static class LegacyConfigImporter
	{
		public const string LegacyFileName = "ClassicalMusicMod_TrackMapping.json";

		public static void TryImport(Mod mod, MusicConfig config)
		{
			if (config == null)
				return;

			string legacyPath = Path.Combine(ConfigManager.ModConfigPath, LegacyFileName);

			try
			{
				if (!File.Exists(legacyPath))
					return;

				LegacyTrackMappingConfig legacy = JsonConvert.DeserializeObject<LegacyTrackMappingConfig>(File.ReadAllText(legacyPath));

				if (legacy?.Tracks == null)
				{
					mod.Logger.Warn($"[ClassicalMusicMod] Found an old {LegacyFileName} but couldn't read it, so it wasn't imported. " +
						"It has been renamed to .old. Your settings are now in the in-game config menu.");
					ArchiveLegacyFile(legacyPath);
					return;
				}

				int imported = 0;

				foreach (LegacyTrackMappingEntry entry in legacy.Tracks)
				{
					if (entry == null)
						continue;

					TrackDefinition track = TrackCatalog.FindByKey(entry.Key);

					if (track == null)
					{
						// e.g. AltOverworldDay: these now follow their main track automatically.
						mod.Logger.Info($"[ClassicalMusicMod] Old config key '{entry.Key}' has no setting of its own anymore - skipped.");
						continue;
					}

					Song song;

					if (!entry.Enabled || string.IsNullOrWhiteSpace(entry.File))
					{
						song = Song.Vanilla;
					}
					else if (!SongLibrary.TryGetSongByFileName(entry.File, out song))
					{
						mod.Logger.Warn($"[ClassicalMusicMod] Old config has '{entry.Key}' set to '{entry.File}', which isn't a song in this " +
							"version. That track keeps its default song.");
						continue;
					}

					track.Set(config, song);
					imported++;
				}

				// Writes ModConfigs/ClassicalMusicMod_MusicConfig.json (on the main menu this just saves to disk).
				ConfigSaveResult result = config.SaveChanges();

				if (result != ConfigSaveResult.Success)
				{
					mod.Logger.Warn($"[ClassicalMusicMod] Couldn't save the imported settings ({result}). The old file was left in place, " +
						"so the import will be tried again next launch.");
					return;
				}

				ArchiveLegacyFile(legacyPath);
				mod.Logger.Info($"[ClassicalMusicMod] Imported {imported} track settings from the old {LegacyFileName}. " +
					"The old file was renamed to .old. From now on, change music in-game under Mod Configuration.");
			}
			catch (Exception ex)
			{
				mod.Logger.Warn($"[ClassicalMusicMod] Couldn't import the old {LegacyFileName}. Default/in-game settings will be used. Details: {ex}");
			}
		}

		private static void ArchiveLegacyFile(string legacyPath)
		{
			File.Move(legacyPath, legacyPath + ".old", overwrite: true);
		}

		// The shape of the old v1.0.x JSON file. Only used for reading it.
		private sealed class LegacyTrackMappingEntry
		{
			public string Key { get; set; }

			public string File { get; set; } = "";

			public bool Enabled { get; set; }
		}

		private sealed class LegacyTrackMappingConfig
		{
			public List<LegacyTrackMappingEntry> Tracks { get; set; }
		}
	}
}
