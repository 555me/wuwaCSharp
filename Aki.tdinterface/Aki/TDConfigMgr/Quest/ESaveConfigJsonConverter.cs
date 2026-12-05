using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESaveConfigJsonConverter : JsonConverter<ESaveConfig>
{
	public override ESaveConfig Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESaveConfig.SaveNew;
		}
		return ESaveConfigExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESaveConfig value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
