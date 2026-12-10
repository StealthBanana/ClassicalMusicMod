using System.Collections.Generic;
using Terraria.ID;

namespace ClassicalMusicMod.Common.Data
{
	/// <summary>
	/// Which vanilla music tracks the mod knows about.
	/// <para/>
	/// IDs are tModLoader 1.4.4 <see cref="MusicID"/> values. (tModLoader 1.4.5 renames many of them, for example
	/// Night -> OverworldNight, so this file is the main thing to revisit when porting to 1.4.5.)
	/// </summary>
	public static class TrackCatalog
	{
		/// <summary>
		/// The looping half of the main menu theme ("Journey's Beginning"). Vanilla has no named constant for it.
		/// The menu first plays <see cref="MusicID.MenuMusic"/> (the version with an intro), and as soon as that
		/// isn't playing it switches to this ID for good. That's why replacing only MenuMusic used to let the
		/// vanilla menu song come back.
		/// </summary>
		public const short MenuMusicLoop = 51;

		/// <summary>
		/// Tracks that have their own setting in the config menu. The keys match the old v1.0.x JSON keys.
		/// </summary>
		public static readonly IReadOnlyList<TrackDefinition> Tracks = new List<TrackDefinition>
		{
			// Surface
			new("OverworldDay", MusicID.OverworldDay, c => c.OverworldDay, (c, v) => c.OverworldDay = v),
			new("Night", MusicID.Night, c => c.Night, (c, v) => c.Night = v),
			new("WindyDay", MusicID.WindyDay, c => c.WindyDay, (c, v) => c.WindyDay = v),
			new("TheHallow", MusicID.TheHallow, c => c.TheHallow, (c, v) => c.TheHallow = v),
			new("Corruption", MusicID.Corruption, c => c.Corruption, (c, v) => c.Corruption = v),
			new("Crimson", MusicID.Crimson, c => c.Crimson, (c, v) => c.Crimson = v),
			new("Desert", MusicID.Desert, c => c.Desert, (c, v) => c.Desert = v),
			new("Ocean", MusicID.Ocean, c => c.Ocean, (c, v) => c.Ocean = v),
			new("OceanNight", MusicID.OceanNight, c => c.OceanNight, (c, v) => c.OceanNight = v),
			new("Jungle", MusicID.Jungle, c => c.Jungle, (c, v) => c.Jungle = v),
			new("JungleNight", MusicID.JungleNight, c => c.JungleNight, (c, v) => c.JungleNight = v),
			new("Snow", MusicID.Snow, c => c.Snow, (c, v) => c.Snow = v),
			new("Mushrooms", MusicID.Mushrooms, c => c.Mushrooms, (c, v) => c.Mushrooms = v),
			new("Graveyard", MusicID.Graveyard, c => c.Graveyard, (c, v) => c.Graveyard = v),
			new("Space", MusicID.Space, c => c.Space, (c, v) => c.Space = v),
			new("SpaceDay", MusicID.SpaceDay, c => c.SpaceDay, (c, v) => c.SpaceDay = v),

			// Underground
			new("Underground", MusicID.Underground, c => c.Underground, (c, v) => c.Underground = v),
			new("UndergroundCorruption", MusicID.UndergroundCorruption, c => c.UndergroundCorruption, (c, v) => c.UndergroundCorruption = v),
			new("UndergroundCrimson", MusicID.UndergroundCrimson, c => c.UndergroundCrimson, (c, v) => c.UndergroundCrimson = v),
			new("UndergroundHallow", MusicID.UndergroundHallow, c => c.UndergroundHallow, (c, v) => c.UndergroundHallow = v),
			new("UndergroundDesert", MusicID.UndergroundDesert, c => c.UndergroundDesert, (c, v) => c.UndergroundDesert = v),
			new("JungleUnderground", MusicID.JungleUnderground, c => c.JungleUnderground, (c, v) => c.JungleUnderground = v),
			new("Ice", MusicID.Ice, c => c.Ice, (c, v) => c.Ice = v),
			new("Shimmer", MusicID.Shimmer, c => c.Shimmer, (c, v) => c.Shimmer = v),
			new("Dungeon", MusicID.Dungeon, c => c.Dungeon, (c, v) => c.Dungeon = v),
			new("Temple", MusicID.Temple, c => c.Temple, (c, v) => c.Temple = v),
			new("Hell", MusicID.Hell, c => c.Hell, (c, v) => c.Hell = v),

			// Weather & sky
			new("Rain", MusicID.Rain, c => c.Rain, (c, v) => c.Rain = v),
			new("MorningRain", MusicID.MorningRain, c => c.MorningRain, (c, v) => c.MorningRain = v),
			new("Monsoon", MusicID.Monsoon, c => c.Monsoon, (c, v) => c.Monsoon = v),
			new("Sandstorm", MusicID.Sandstorm, c => c.Sandstorm, (c, v) => c.Sandstorm = v),
			new("Eerie", MusicID.Eerie, c => c.Eerie, (c, v) => c.Eerie = v),
			new("Eclipse", MusicID.Eclipse, c => c.Eclipse, (c, v) => c.Eclipse = v),

			// Events
			new("SlimeRain", MusicID.SlimeRain, c => c.SlimeRain, (c, v) => c.SlimeRain = v),
			new("GoblinInvasion", MusicID.GoblinInvasion, c => c.GoblinInvasion, (c, v) => c.GoblinInvasion = v),
			new("PirateInvasion", MusicID.PirateInvasion, c => c.PirateInvasion, (c, v) => c.PirateInvasion = v),
			new("OldOnesArmy", MusicID.OldOnesArmy, c => c.OldOnesArmy, (c, v) => c.OldOnesArmy = v),
			new("PumpkinMoon", MusicID.PumpkinMoon, c => c.PumpkinMoon, (c, v) => c.PumpkinMoon = v),
			new("FrostMoon", MusicID.FrostMoon, c => c.FrostMoon, (c, v) => c.FrostMoon = v),
			new("MartianMadness", MusicID.MartianMadness, c => c.MartianMadness, (c, v) => c.MartianMadness = v),
			new("TheTowers", MusicID.TheTowers, c => c.TheTowers, (c, v) => c.TheTowers = v),

			// Bosses
			new("Boss1", MusicID.Boss1, c => c.Boss1, (c, v) => c.Boss1 = v),
			new("Boss2", MusicID.Boss2, c => c.Boss2, (c, v) => c.Boss2 = v),
			new("Boss3", MusicID.Boss3, c => c.Boss3, (c, v) => c.Boss3 = v),
			new("Boss4", MusicID.Boss4, c => c.Boss4, (c, v) => c.Boss4 = v),
			new("Boss5", MusicID.Boss5, c => c.Boss5, (c, v) => c.Boss5 = v),
			new("QueenSlime", MusicID.QueenSlime, c => c.QueenSlime, (c, v) => c.QueenSlime = v),
			new("Deerclops", MusicID.Deerclops, c => c.Deerclops, (c, v) => c.Deerclops = v),
			new("Plantera", MusicID.Plantera, c => c.Plantera, (c, v) => c.Plantera = v),
			new("EmpressOfLight", MusicID.EmpressOfLight, c => c.EmpressOfLight, (c, v) => c.EmpressOfLight = v),
			new("DukeFishron", MusicID.DukeFishron, c => c.DukeFishron, (c, v) => c.DukeFishron = v),
			new("LunarBoss", MusicID.LunarBoss, c => c.LunarBoss, (c, v) => c.LunarBoss = v),

			// Town & menus
			new("TownDay", MusicID.TownDay, c => c.TownDay, (c, v) => c.TownDay = v),
			new("TownNight", MusicID.TownNight, c => c.TownNight, (c, v) => c.TownNight = v),
			new("MenuMusic", MusicID.MenuMusic, c => c.MenuMusic, (c, v) => c.MenuMusic = v),
			new("Title", MusicID.Title, c => c.Title, (c, v) => c.Title = v),
			new("Credits", MusicID.Credits, c => c.Credits, (c, v) => c.Credits = v),
		};

		/// <summary>
		/// Tracks without a setting of their own. Each one borrows the song of another track.
		/// <para/>
		/// Deliberately NOT here: <see cref="MusicID.RainSoundEffect"/> (28) and ID 45. Those are ambient sound loops
		/// (rain and wind noise) that play on top of the music, so they must never be replaced with a song.
		/// </summary>
		public static readonly IReadOnlyList<AlternateTrack> AlternateTracks = new List<AlternateTrack>
		{
			// Same song, second copy: always follows, even with the alternate-tracks option off.
			new(MenuMusicLoop, MusicID.MenuMusic, alwaysFollow: true),

			// Alternate versions of normal tracks.
			new(MusicID.AltOverworldDay, MusicID.OverworldDay),
			new(MusicID.DayRemix, MusicID.OverworldDay),
			new(MusicID.AltUnderground, MusicID.Underground),
			new(MusicID.ConsoleMenu, MusicID.MenuMusic),

			// "Otherworldly" soundtrack (the Terraria: Otherworld tracks, used in Drunk World seeds and by players
			// who switch to that soundtrack once it's unlocked). Each follows the closest main track.
			new(MusicID.OtherworldlyRain, MusicID.Rain),
			new(MusicID.OtherworldlyDay, MusicID.OverworldDay),
			new(MusicID.OtherworldlyNight, MusicID.Night),
			new(MusicID.OtherworldlyUnderground, MusicID.Underground),
			new(MusicID.OtherworldlyDesert, MusicID.Desert),
			new(MusicID.OtherworldlyOcean, MusicID.Ocean),
			new(MusicID.OtherworldlyMushrooms, MusicID.Mushrooms),
			new(MusicID.OtherworldlyDungeon, MusicID.Dungeon),
			new(MusicID.OtherworldlySpace, MusicID.Space),
			new(MusicID.OtherworldlyUnderworld, MusicID.Hell),
			new(MusicID.OtherworldlySnow, MusicID.Snow),
			new(MusicID.OtherworldlyCorruption, MusicID.Corruption),
			new(MusicID.OtherworldlyUGCorrption, MusicID.UndergroundCorruption), // (sic) - vanilla's spelling
			new(MusicID.OtherworldlyCrimson, MusicID.Crimson),
			new(MusicID.OtherworldlyUGCrimson, MusicID.UndergroundCrimson),
			new(MusicID.OtherworldlyIce, MusicID.Ice),
			new(MusicID.OtherworldlyUGHallow, MusicID.UndergroundHallow),
			new(MusicID.OtherworldlyEerie, MusicID.Eerie),
			new(MusicID.OtherworldlyBoss1, MusicID.Boss1),
			new(MusicID.OtherworldlyBoss2, MusicID.Boss2),
			new(MusicID.OtherworldlyInvasion, MusicID.GoblinInvasion),
			new(MusicID.OtherworldlyTowers, MusicID.TheTowers),
			new(MusicID.OtherworldlyLunarBoss, MusicID.LunarBoss),
			new(MusicID.OtherworldlyPlantera, MusicID.Plantera),
			new(MusicID.OtherworldlyJungle, MusicID.Jungle),
			new(MusicID.OtherworldlyWoF, MusicID.Boss2), // normal soundtrack plays Boss 2 for the Wall of Flesh
			new(MusicID.OtherworldlyHallow, MusicID.TheHallow),
		};

		/// <summary>Finds a track by its config/JSON key (case-insensitive). Used by the old-config importer.</summary>
		public static TrackDefinition FindByKey(string key)
		{
			if (string.IsNullOrWhiteSpace(key))
				return null;

			foreach (TrackDefinition track in Tracks)
			{
				if (string.Equals(track.Key, key.Trim(), System.StringComparison.OrdinalIgnoreCase))
					return track;
			}

			return null;
		}
	}
}
