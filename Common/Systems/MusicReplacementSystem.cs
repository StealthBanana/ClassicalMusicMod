using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using ClassicalMusicMod.Common.Configs;
using ClassicalMusicMod.Common.Data;
using log4net;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ClassicalMusicMod.Common.Systems
{
	/// <summary>
	/// Swaps vanilla music for the mod's songs.
	/// <para/>
	/// HOW IT WORKS (v1.1+)
	/// <br/>Every song in Assets/Music is already registered by tModLoader as a normal modded music track
	/// (the same way boss mods add their music). Each update, vanilla first decides which track it wants
	/// (<see cref="Main.newMusic"/>). Just before that choice takes effect, this system checks whether it's a
	/// vanilla track we replace, and if so points <see cref="Main.newMusic"/> at our song's music slot.
	/// The game's own code then plays, fades and loops it like any other track.
	/// <para/>
	/// Why this replaced the v1.0 approach (overwriting entries in the game's internal AudioTracks array with reflection):
	/// <br/>- On unload, v1.0 disposed its tracks but left them in the game's array and never put the vanilla
	///   tracks back. After disabling, rebuilding or reloading the mod, the game was left holding destroyed
	///   tracks, which caused silence or crashes.
	/// <br/>- Vanilla rebuilds that array whenever resource packs are applied (at startup, when its music finishes
	///   loading, and when the player changes packs) and calls Dispose() on any track it didn't create, ours included.
	/// <br/>- Each song was copied fully into RAM (twice if it was used for two slots), and fresh copies were made
	///   every time a world was left. Now tModLoader streams each song once, and closes it when the mod unloads.
	/// <br/>- Two slots that share a song (e.g. Rain and Monsoon) now carry on smoothly instead of restarting.
	/// </summary>
	public class MusicReplacementSystem : ModSystem
	{
		/// <summary>
		/// Lookup table: index = vanilla music ID, value = modded music slot to play instead (0 = don't replace).
		/// It's rebuilt as a whole new array whenever settings change and swapped in with one write, so the audio code
		/// (main thread) never sees a half-built table while the mod is loading on another thread.
		/// </summary>
		private static int[] _redirects;

		/// <summary>Song -> modded music slot. Null until the mod has finished loading.</summary>
		private static Dictionary<Song, int> _songSlots;

		// Which vanilla track was replaced on the most recent audio update, and by what.
		// Only touched on the main thread. Used to keep Music Box recording working.
		private static int _lastVanillaMusic = -1;
		private static int _lastRedirectTarget = -1;

		private static ILog _logger;
		private static bool _hookErrorLogged;

		public override void Load()
		{
			if (Main.dedServ)
				return;

			_logger = Mod.Logger;

			// tModLoader removes these hooks automatically when the mod unloads (MonoModHooks.RemoveAll).
			On_LegacyAudioSystem.UpdateMisc += RedirectMusic;
			On_Player.ApplyEquipFunctional += KeepMusicBoxRecordingVanillaTracks;
		}

		public override void PostSetupContent()
		{
			if (Main.dedServ)
				return;

			// Every music file is registered by now, so we can look up each song's music slot.
			_songSlots = FindSongSlots();

			// One-time import of the v1.0.x JSON file, if this player still has one.
			LegacyConfigImporter.TryImport(Mod, MusicConfig.Instance);

			ApplyConfig(MusicConfig.Instance);
		}

		public override void Unload()
		{
			Volatile.Write(ref _redirects, null);
			_songSlots = null;
			_lastVanillaMusic = -1;
			_lastRedirectTarget = -1;
			_hookErrorLogged = false;
			_logger = null;
		}

		/// <summary>
		/// Rebuilds the lookup table from the config. Called after loading and whenever the player saves the config.
		/// Safe to call at any time. It does nothing until the mod has finished loading.
		/// </summary>
		public static void ApplyConfig(MusicConfig config)
		{
			Dictionary<Song, int> songSlots = _songSlots;

			if (config == null || songSlots == null)
				return;

			int[] table = BuildRedirectTable(config, songSlots, out int replacedCount);
			Volatile.Write(ref _redirects, table);

			_logger?.Info(config.EnableMod
				? $"[ClassicalMusicMod] Music settings applied: {replacedCount} vanilla tracks will play classical music."
				: "[ClassicalMusicMod] Music settings applied: the mod is switched off in its config, so vanilla music plays.");
		}

		private static int[] BuildRedirectTable(MusicConfig config, Dictionary<Song, int> songSlots, out int replacedCount)
		{
			// Only vanilla IDs (0 to MusicID.Count - 1) are ever redirected. Modded tracks from other mods are left alone.
			int[] table = new int[MusicID.Count];
			replacedCount = 0;

			if (!config.EnableMod)
				return table;

			foreach (TrackDefinition track in TrackCatalog.Tracks)
			{
				Song song = track.Get(config);

				if (song != Song.Vanilla && songSlots.TryGetValue(song, out int slot))
					table[track.MusicId] = slot;
			}

			// Alternates borrow from the main tracks, so this must run after the loop above.
			foreach (AlternateTrack alternate in TrackCatalog.AlternateTracks)
			{
				if (alternate.AlwaysFollow || config.ReplaceAlternateTracks)
					table[alternate.MusicId] = table[alternate.FollowsMusicId];
			}

			foreach (int slot in table)
			{
				if (slot > 0)
					replacedCount++;
			}

			return table;
		}

		/// <summary>Finds the music slot tModLoader gave each bundled song, and logs any file that's missing or unused.</summary>
		private Dictionary<Song, int> FindSongSlots()
		{
			var slots = new Dictionary<Song, int>();
			var expectedFiles = new HashSet<string>(StringComparer.Ordinal);

			foreach (KeyValuePair<Song, string> pair in SongLibrary.FileNames)
			{
				string assetPath = SongLibrary.MusicFolder + pair.Value;
				expectedFiles.Add(assetPath);

				int slot = MusicLoader.GetMusicSlot(Mod, assetPath);

				if (slot > 0)
				{
					slots[pair.Key] = slot;
				}
				else
				{
					Mod.Logger.Warn($"[ClassicalMusicMod] Song '{pair.Key}' expects the file '{assetPath}' (.ogg, .mp3 or .wav), " +
						"but it isn't in the mod. Tracks set to this song will play vanilla music. " +
						"Check that the file name in SongLibrary.cs matches the file exactly (it is case-sensitive).");
				}
			}

			// Developer help: point out music files that were packed into the mod but can't be chosen anywhere.
			List<string> packedFiles = Mod.GetFileNames();

			if (packedFiles != null)
			{
				foreach (string file in packedFiles)
				{
					string normalized = file.Replace('\\', '/');

					if (!normalized.StartsWith(SongLibrary.MusicFolder, StringComparison.Ordinal))
						continue;

					string extension = Path.GetExtension(normalized).ToLowerInvariant();
					if (extension != ".ogg" && extension != ".mp3" && extension != ".wav")
						continue;

					string withoutExtension = normalized.Substring(0, normalized.Length - extension.Length);

					if (!expectedFiles.Contains(withoutExtension))
					{
						Mod.Logger.Info($"[ClassicalMusicMod] '{normalized}' is in the mod but isn't listed in SongLibrary.cs, " +
							"so it can't be picked in the config yet.");
					}
				}
			}

			return slots;
		}

		/// <summary>
		/// Hook on the call vanilla makes right before "curMusic = newMusic" in Main.UpdateAudio.
		/// This runs every update, on the main menu as well as in-game, so menu music is covered too.
		/// </summary>
		private static void RedirectMusic(On_LegacyAudioSystem.orig_UpdateMisc orig, LegacyAudioSystem self)
		{
			try
			{
				RedirectNewMusic(self);
			}
			catch (Exception ex)
			{
				// Never let an error escape into Main.UpdateAudio. Vanilla counts audio errors and mutes all music after 100.
				_lastRedirectTarget = -1;

				if (!_hookErrorLogged)
				{
					_hookErrorLogged = true;
					_logger?.Error("[ClassicalMusicMod] Error while choosing music. Vanilla music will play where this happens. " +
						"(Logged once.)", ex);
				}
			}

			orig(self);
		}

		private static void RedirectNewMusic(LegacyAudioSystem audio)
		{
			_lastRedirectTarget = -1;

			int[] table = Volatile.Read(ref _redirects);
			int vanillaMusic = Main.newMusic;

			if (table == null || vanillaMusic <= 0 || vanillaMusic >= table.Length)
				return;

			int target = table[vanillaMusic];

			if (target <= 0)
				return;

			// Make sure the slot really exists right now (it always should, but mod loading/unloading resizes these arrays).
			IAudioTrack[] tracks = audio?.AudioTracks;

			if (tracks == null || target >= tracks.Length || target >= Main.musicFade.Length || tracks[target] == null)
				return;

			Main.newMusic = target;
			_lastVanillaMusic = vanillaMusic;
			_lastRedirectTarget = target;
		}

		/// <summary>
		/// A blank Music Box records whatever track is playing by reading <see cref="Main.curMusic"/>.
		/// Since that now holds our modded slot, vanilla wouldn't know which box to make. For the moment the
		/// recording code runs, this shows it the original vanilla track ID instead, so you still get e.g.
		/// "Music Box (Overworld Day)", which then plays the classical song.
		/// </summary>
		private static void KeepMusicBoxRecordingVanillaTracks(On_Player.orig_ApplyEquipFunctional orig, Player self, Item currentItem, bool hideVisual)
		{
			if (currentItem != null && currentItem.type == ItemID.MusicBox
				&& _lastRedirectTarget > 0 && _lastVanillaMusic > 0 && Main.curMusic == _lastRedirectTarget)
			{
				int playingMusic = Main.curMusic;
				Main.curMusic = _lastVanillaMusic;

				try
				{
					orig(self, currentItem, hideVisual);
				}
				finally
				{
					Main.curMusic = playingMusic;
				}

				return;
			}

			orig(self, currentItem, hideVisual);
		}
	}
}
