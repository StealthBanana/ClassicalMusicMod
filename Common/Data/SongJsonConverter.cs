using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ClassicalMusicMod.Common.Data
{
	/// <summary>
	/// Saves <see cref="Song"/> values in the config file as readable names ("ClairDeLune") instead of numbers.
	/// <para/>
	/// If the config file contains a name this version doesn't know (for example a song that was later removed),
	/// that one track just keeps its default song. A plain StringEnumConverter would throw instead,
	/// and tModLoader reacts to that by deleting the player's whole config file.
	/// </summary>
	public class SongJsonConverter : StringEnumConverter
	{
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			try
			{
				return base.ReadJson(reader, objectType, existingValue, serializer);
			}
			catch (JsonSerializationException)
			{
				return existingValue ?? Song.Vanilla;
			}
		}
	}
}
