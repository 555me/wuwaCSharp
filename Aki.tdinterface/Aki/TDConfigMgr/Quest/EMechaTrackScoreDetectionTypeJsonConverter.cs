using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EMechaTrackScoreDetectionTypeJsonConverter : JsonConverter<EMechaTrackScoreDetectionType>
{
	public override EMechaTrackScoreDetectionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMechaTrackScoreDetectionType.StuntAction;
		}
		return EMechaTrackScoreDetectionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMechaTrackScoreDetectionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
