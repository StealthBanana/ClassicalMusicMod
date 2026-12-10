using System;
using ClassicalMusicMod.Common.Configs;

namespace ClassicalMusicMod.Common.Data
{
	/// <summary>
	/// One vanilla music track that players can pick a song for in the config menu.
	/// <para/>
	/// <see cref="Key"/> is both the name of the field in <see cref="MusicConfig"/> and the "Key" used by the
	/// old v1.0.x JSON file, which is what lets old settings be imported automatically.
	/// <see cref="Get"/>/<see cref="Set"/> read and write that config field directly, so a typo is a compile error
	/// instead of a silent bug.
	/// </summary>
	public sealed class TrackDefinition
	{
		public string Key { get; }

		/// <summary>The vanilla <see cref="Terraria.ID.MusicID"/> this entry replaces.</summary>
		public short MusicId { get; }

		public Func<MusicConfig, Song> Get { get; }

		public Action<MusicConfig, Song> Set { get; }

		public TrackDefinition(string key, short musicId, Func<MusicConfig, Song> get, Action<MusicConfig, Song> set)
		{
			Key = key;
			MusicId = musicId;
			Get = get;
			Set = set;
		}
	}

	/// <summary>
	/// A vanilla track with no setting of its own. It plays whatever song its "main" track plays,
	/// e.g. the alternate Overworld Day theme follows Overworld Day, and Otherworldly Night follows Night.
	/// </summary>
	public sealed class AlternateTrack
	{
		/// <summary>The vanilla music ID that gets redirected.</summary>
		public short MusicId { get; }

		/// <summary>The vanilla music ID whose song it borrows.</summary>
		public short FollowsMusicId { get; }

		/// <summary>
		/// True when this isn't really a separate song, just a second copy of the same one
		/// (the looping half of the main menu theme). Those always follow, even when the
		/// "Replace alternate &amp; Otherworldly tracks" option is off.
		/// </summary>
		public bool AlwaysFollow { get; }

		public AlternateTrack(short musicId, short followsMusicId, bool alwaysFollow = false)
		{
			MusicId = musicId;
			FollowsMusicId = followsMusicId;
			AlwaysFollow = alwaysFollow;
		}
	}
}
