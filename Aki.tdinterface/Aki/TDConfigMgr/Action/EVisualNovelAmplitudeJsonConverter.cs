using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelAmplitudeJsonConverter : JsonConverter<EVisualNovelAmplitude>
{
	public override EVisualNovelAmplitude Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelAmplitude.Small;
		}
		return EVisualNovelAmplitudeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelAmplitude value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
