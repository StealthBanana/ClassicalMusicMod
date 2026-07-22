using System.Collections.Generic;

namespace ClassicalMusicMod.Common.Data
{
	public class TrackMappingEntry
	{
		public string Key { get; set; }

		public string File { get; set; } = "";

		public bool Enabled { get; set; } = false;
	}

	public class TrackMappingConfig
	{
		public List<TrackMappingEntry> Tracks { get; set; } = new List<TrackMappingEntry>();
	}
}
