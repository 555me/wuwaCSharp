using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESkiConfigJsonConverter : JsonConverter<ESkiConfig>
{
	public override ESkiConfig Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESkiConfig.Open;
		}
		return ESkiConfigExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESkiConfig value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
