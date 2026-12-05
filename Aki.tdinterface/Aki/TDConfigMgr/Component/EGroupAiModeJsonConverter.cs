using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGroupAiModeJsonConverter : JsonConverter<EGroupAiMode>
{
	public override EGroupAiMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGroupAiMode.Default;
		}
		return EGroupAiModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGroupAiMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
