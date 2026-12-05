using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETrackTypeJsonConverter : JsonConverter<ETrackType>
{
	public override ETrackType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrackType.Locations;
		}
		return ETrackTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrackType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
