using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETrackViewModeJsonConverter : JsonConverter<ETrackViewMode>
{
	public override ETrackViewMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrackViewMode.All;
		}
		return ETrackViewModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrackViewMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
