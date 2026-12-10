using System.Collections.Generic;
using Newtonsoft.Json;

namespace ClassicalMusicMod.Common.Data
{
	/// <summary>
	/// Every song bundled in Assets/Music, plus <see cref="Vanilla"/> ("don't replace this track").
	/// <para/>
	/// The in-game config stores these by NAME (e.g. "ClairDeLune"), not by number, so adding, removing or
	/// re-ordering songs later never scrambles anyone's saved settings.
	/// <para/>
	/// To add a song: drop the .ogg into Assets/Music, add a value here, add it to <see cref="SongLibrary.FileNames"/>,
	/// and give it a Label in Localization/en-US_Mods.ClassicalMusicMod.hjson (tModLoader adds a placeholder on build if you forget).
	/// </summary>
	[JsonConverter(typeof(SongJsonConverter))]
	public enum Song
	{
		Vanilla,
		HungarianDancesNo5,
		AMidsummerNightsDream,
		AllegroConBrio,
		ArrivalOfTheQueenOfSheba,
		AveVerumCorpus,
		BachPrelude,
		BachPreludeAndFugue,
		CanBeReplacedNotTooGood,
		Cancan,
		Canon,
		CarminaBuranaFortunePlango,
		ChansonDuToreador,
		ClairDeLune,
		DanceOfTheSugarPlumFairy,
		DarkIsTheNight,
		DiesIrae,
		DuelOfTheFates,
		EntryOfTheGladiators,
		FeeDesLilas,
		FlightOfTheBumblebee,
		FourSeasonsAutumn,
		FourSeasonsSummer,
		FourSeasonsWinter,
		FromTheNewWorld,
		FurElise,
		GnossienneNo1,
		GymnopedieNo1,
		HallOfMountainKing,
		HowlsMovingCastle,
		LArlesienneFarandole,
		LaLeconParticuliere,
		LeGrandCahier,
		LeNozzeDiFigaro,
		MarchaRadetzky,
		MasqueradeSuiteWaltz,
		MoonlightSonata,
		Nocturne,
		NutcrackerMarch,
		NutcrackerTrepak,
		OFortuna,
		OldDoll,
		OrchestralSuiteBadinerie,
		OvertureAllegroVivo,
		PachelbelCanonInD,
		PaquitaVariation5,
		RequiemLacrimosa,
		RomeoAndJulietMontagueAndCapulets,
		SpookyPiano,
		TarantellaNapoletana,
		TheRoyalFireworks,
		TheWashingtonPost,
		ToccataAndFugue,
		WaltzMusic,
		WaltzNo19,
		WaltzNo2,
		WilliamTellOvertureFinale,
	}

	public static class SongLibrary
	{
		/// <summary>Folder (inside the mod) that holds the music files.</summary>
		public const string MusicFolder = "Assets/Music/";

		/// <summary>
		/// Song -> file name inside Assets/Music, WITHOUT the extension (.ogg/.mp3/.wav all work).
		/// File names are case-sensitive and must match exactly.
		/// </summary>
		public static readonly IReadOnlyDictionary<Song, string> FileNames = new Dictionary<Song, string>
		{
			[Song.HungarianDancesNo5] = "21 Hungarian Dances No5",
			[Song.AMidsummerNightsDream] = "A Midsummer Nights Dream",
			[Song.AllegroConBrio] = "Allegro con brio",
			[Song.ArrivalOfTheQueenOfSheba] = "Arrival of the Queen of Sheba",
			[Song.AveVerumCorpus] = "Ave Verum Corpus",
			[Song.BachPrelude] = "Bach Prelude",
			[Song.BachPreludeAndFugue] = "Bach Prelude and Fugue",
			[Song.CanBeReplacedNotTooGood] = "Can Be replaced, not too good",
			[Song.Cancan] = "Cancan",
			[Song.Canon] = "Canon",
			[Song.CarminaBuranaFortunePlango] = "Carmina Burana Fortune Plango",
			[Song.ChansonDuToreador] = "Chanson du Toreador",
			[Song.ClairDeLune] = "Clair De Lune",
			[Song.DanceOfTheSugarPlumFairy] = "Dance of the Sugar Plum Fairy",
			[Song.DarkIsTheNight] = "Dark is the Night",
			[Song.DiesIrae] = "Dies Irae",
			[Song.DuelOfTheFates] = "Duel of the Fates",
			[Song.EntryOfTheGladiators] = "Entry of the Gladiators",
			[Song.FeeDesLilas] = "Fee des Lilas",
			[Song.FlightOfTheBumblebee] = "Flight of the Bumblebee",
			[Song.FourSeasonsAutumn] = "Four Seasons Autumn",
			[Song.FourSeasonsSummer] = "Four Seasons Summer",
			[Song.FourSeasonsWinter] = "Four Seasons Winter",
			[Song.FromTheNewWorld] = "From the New World",
			[Song.FurElise] = "Fur Elise",
			[Song.GnossienneNo1] = "Gnossienne No1",
			[Song.GymnopedieNo1] = "Gymnopedie No1",
			[Song.HallOfMountainKing] = "Hall of Mountain King",
			[Song.HowlsMovingCastle] = "Howls Moving Castle",
			[Song.LArlesienneFarandole] = "L'Arlesienne Farandole",
			[Song.LaLeconParticuliere] = "La Lecon Particuliere",
			[Song.LeGrandCahier] = "Le Grand Cahier",
			[Song.LeNozzeDiFigaro] = "Le Nozze Di Figaro",
			[Song.MarchaRadetzky] = "Marcha Radetzky",
			[Song.MasqueradeSuiteWaltz] = "Masquerade Suite Waltz",
			[Song.MoonlightSonata] = "Moonlight Sonata",
			[Song.Nocturne] = "Nocturne",
			[Song.NutcrackerMarch] = "Nutcracker March",
			[Song.NutcrackerTrepak] = "Nutcracker Trepak",
			[Song.OFortuna] = "O Fortuna",
			[Song.OldDoll] = "Old Doll",
			[Song.OrchestralSuiteBadinerie] = "Orchestral Suite Badinerie",
			[Song.OvertureAllegroVivo] = "Overture Allegro Vivo",
			[Song.PachelbelCanonInD] = "Pachelbel Canon In D",
			[Song.PaquitaVariation5] = "Paquita Variation 5",
			[Song.RequiemLacrimosa] = "Requiem Lacrimosa",
			[Song.RomeoAndJulietMontagueAndCapulets] = "Romeo and Juliet Montague and Capulets",
			[Song.SpookyPiano] = "Spooky Piano",
			[Song.TarantellaNapoletana] = "Tarantella Napoletana",
			[Song.TheRoyalFireworks] = "The Royal Fireworks",
			[Song.TheWashingtonPost] = "The Washington Post",
			[Song.ToccataAndFugue] = "Tocatta and Fugue",
			[Song.WaltzMusic] = "Waltz Music",
			[Song.WaltzNo19] = "Waltz No19",
			[Song.WaltzNo2] = "Waltz No2",
			[Song.WilliamTellOvertureFinale] = "William Tell Overture Finale",
		};

		/// <summary>The tModLoader path of a song, e.g. "Assets/Music/Clair De Lune". Null for <see cref="Song.Vanilla"/>.</summary>
		public static string GetAssetPath(Song song)
		{
			return FileNames.TryGetValue(song, out string file) ? MusicFolder + file : null;
		}

		/// <summary>Finds the song for a file name (used when importing the old v1.0.x JSON config). Case-insensitive.</summary>
		public static bool TryGetSongByFileName(string fileName, out Song song)
		{
			if (!string.IsNullOrWhiteSpace(fileName))
			{
				string trimmed = fileName.Trim();

				foreach (KeyValuePair<Song, string> pair in FileNames)
				{
					if (string.Equals(pair.Value, trimmed, System.StringComparison.OrdinalIgnoreCase))
					{
						song = pair.Key;
						return true;
					}
				}
			}

			song = Song.Vanilla;
			return false;
		}
	}
}
