using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGroupFinishConfigJsonConverter : JsonConverter<EGroupFinishConfig>
{
	public override EGroupFinishConfig Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGroupFinishConfig.Silence;
		}
		return EGroupFinishConfigExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGroupFinishConfig value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
