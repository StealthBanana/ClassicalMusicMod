using System.ComponentModel;
using ClassicalMusicMod.Common.Data;
using ClassicalMusicMod.Common.Systems;
using Terraria.ModLoader.Config;

namespace ClassicalMusicMod.Common.Configs
{
	/// <summary>
	/// The in-game settings page (Settings -> Mod Configuration -> Classical Music, or the gear icon next to the mod
	/// in the Mods menu). It's saved to Documents/My Games/Terraria/tModLoader/ModConfigs/ClassicalMusicMod_MusicConfig.json.
	/// <para/>
	/// Labels and tooltips come from Localization/en-US_Mods.ClassicalMusicMod.hjson.
	/// Every field has a [DefaultValue] that matches its starting value. tModLoader uses it for the
	/// "Restore Defaults" button and to keep the saved file small.
	/// <para/>
	/// Changes apply instantly when the player presses Save. No reload is needed.
	/// </summary>
	public class MusicConfig : ModConfig
	{
		// Music is purely client-side, so each player has their own settings.
		public override ConfigScope Mode => ConfigScope.ClientSide;

		// tModLoader fills this in automatically (and clears it on unload).
		public static MusicConfig Instance;

		[Header("General")]
		[DefaultValue(true)]
		public bool EnableMod = true;

		[DefaultValue(true)]
		public bool ReplaceAlternateTracks = true;

		[Header("Surface")]
		[DefaultValue(Song.OrchestralSuiteBadinerie)]
		public Song OverworldDay = Song.OrchestralSuiteBadinerie;

		[DefaultValue(Song.ClairDeLune)]
		public Song Night = Song.ClairDeLune;

		[DefaultValue(Song.AMidsummerNightsDream)]
		public Song WindyDay = Song.AMidsummerNightsDream;

		[DefaultValue(Song.HowlsMovingCastle)]
		public Song TheHallow = Song.HowlsMovingCastle;

		[DefaultValue(Song.DarkIsTheNight)]
		public Song Corruption = Song.DarkIsTheNight;

		[DefaultValue(Song.MoonlightSonata)]
		public Song Crimson = Song.MoonlightSonata;

		[DefaultValue(Song.Nocturne)]
		public Song Desert = Song.Nocturne;

		[DefaultValue(Song.CanBeReplacedNotTooGood)]
		public Song Ocean = Song.CanBeReplacedNotTooGood;

		[DefaultValue(Song.LaLeconParticuliere)]
		public Song OceanNight = Song.LaLeconParticuliere;

		[DefaultValue(Song.LArlesienneFarandole)]
		public Song Jungle = Song.LArlesienneFarandole;

		[DefaultValue(Song.LeNozzeDiFigaro)]
		public Song JungleNight = Song.LeNozzeDiFigaro;

		[DefaultValue(Song.DanceOfTheSugarPlumFairy)]
		public Song Snow = Song.DanceOfTheSugarPlumFairy;

		[DefaultValue(Song.WaltzMusic)]
		public Song Mushrooms = Song.WaltzMusic;

		[DefaultValue(Song.RequiemLacrimosa)]
		public Song Graveyard = Song.RequiemLacrimosa;

		[DefaultValue(Song.BachPrelude)]
		public Song Space = Song.BachPrelude;

		[DefaultValue(Song.WilliamTellOvertureFinale)]
		public Song SpaceDay = Song.WilliamTellOvertureFinale;

		[Header("Underground")]
		[DefaultValue(Song.WaltzNo19)]
		public Song Underground = Song.WaltzNo19;

		[DefaultValue(Song.OldDoll)]
		public Song UndergroundCorruption = Song.OldDoll;

		[DefaultValue(Song.SpookyPiano)]
		public Song UndergroundCrimson = Song.SpookyPiano;

		[DefaultValue(Song.PaquitaVariation5)]
		public Song UndergroundHallow = Song.PaquitaVariation5;

		[DefaultValue(Song.LeGrandCahier)]
		public Song UndergroundDesert = Song.LeGrandCahier;

		[DefaultValue(Song.BachPreludeAndFugue)]
		public Song JungleUnderground = Song.BachPreludeAndFugue;

		[DefaultValue(Song.PachelbelCanonInD)]
		public Song Ice = Song.PachelbelCanonInD;

		[DefaultValue(Song.Canon)]
		public Song Shimmer = Song.Canon;

		[DefaultValue(Song.HallOfMountainKing)]
		public Song Dungeon = Song.HallOfMountainKing;

		[DefaultValue(Song.AveVerumCorpus)]
		public Song Temple = Song.AveVerumCorpus;

		[DefaultValue(Song.RomeoAndJulietMontagueAndCapulets)]
		public Song Hell = Song.RomeoAndJulietMontagueAndCapulets;

		[Header("WeatherAndSky")]
		[DefaultValue(Song.FurElise)]
		public Song Rain = Song.FurElise;

		[DefaultValue(Song.NutcrackerTrepak)]
		public Song MorningRain = Song.NutcrackerTrepak;

		[DefaultValue(Song.FurElise)]
		public Song Monsoon = Song.FurElise;

		[DefaultValue(Song.OvertureAllegroVivo)]
		public Song Sandstorm = Song.OvertureAllegroVivo;

		[DefaultValue(Song.TheWashingtonPost)]
		public Song Eerie = Song.TheWashingtonPost;

		[DefaultValue(Song.ToccataAndFugue)]
		public Song Eclipse = Song.ToccataAndFugue;

		[Header("Events")]
		[DefaultValue(Song.FourSeasonsAutumn)]
		public Song SlimeRain = Song.FourSeasonsAutumn;

		[DefaultValue(Song.MarchaRadetzky)]
		public Song GoblinInvasion = Song.MarchaRadetzky;

		[DefaultValue(Song.FourSeasonsSummer)]
		public Song PirateInvasion = Song.FourSeasonsSummer;

		[DefaultValue(Song.FeeDesLilas)]
		public Song OldOnesArmy = Song.FeeDesLilas;

		[DefaultValue(Song.ChansonDuToreador)]
		public Song PumpkinMoon = Song.ChansonDuToreador;

		[DefaultValue(Song.NutcrackerMarch)]
		public Song FrostMoon = Song.NutcrackerMarch;

		[DefaultValue(Song.EntryOfTheGladiators)]
		public Song MartianMadness = Song.EntryOfTheGladiators;

		[DefaultValue(Song.DuelOfTheFates)]
		public Song TheTowers = Song.DuelOfTheFates;

		[Header("Bosses")]
		[DefaultValue(Song.CarminaBuranaFortunePlango)]
		public Song Boss1 = Song.CarminaBuranaFortunePlango;

		[DefaultValue(Song.FromTheNewWorld)]
		public Song Boss2 = Song.FromTheNewWorld;

		[DefaultValue(Song.OFortuna)]
		public Song Boss3 = Song.OFortuna;

		[DefaultValue(Song.AllegroConBrio)]
		public Song Boss4 = Song.AllegroConBrio;

		[DefaultValue(Song.FlightOfTheBumblebee)]
		public Song Boss5 = Song.FlightOfTheBumblebee;

		[DefaultValue(Song.HungarianDancesNo5)]
		public Song QueenSlime = Song.HungarianDancesNo5;

		[DefaultValue(Song.FourSeasonsWinter)]
		public Song Deerclops = Song.FourSeasonsWinter;

		[DefaultValue(Song.MasqueradeSuiteWaltz)]
		public Song Plantera = Song.MasqueradeSuiteWaltz;

		[DefaultValue(Song.Cancan)]
		public Song EmpressOfLight = Song.Cancan;

		[DefaultValue(Song.TarantellaNapoletana)]
		public Song DukeFishron = Song.TarantellaNapoletana;

		[DefaultValue(Song.DiesIrae)]
		public Song LunarBoss = Song.DiesIrae;

		[Header("TownAndMenus")]
		[DefaultValue(Song.ArrivalOfTheQueenOfSheba)]
		public Song TownDay = Song.ArrivalOfTheQueenOfSheba;

		[DefaultValue(Song.GymnopedieNo1)]
		public Song TownNight = Song.GymnopedieNo1;

		[DefaultValue(Song.GnossienneNo1)]
		public Song MenuMusic = Song.GnossienneNo1;

		[DefaultValue(Song.Vanilla)]
		public Song Title = Song.Vanilla;

		[DefaultValue(Song.TheRoyalFireworks)]
		public Song Credits = Song.TheRoyalFireworks;

		public override void OnChanged()
		{
			// Called after loading and every time the player saves new settings.
			// Before the mod has finished loading this does nothing, and MusicReplacementSystem applies the config itself.
			MusicReplacementSystem.ApplyConfig(this);
		}
	}
}
