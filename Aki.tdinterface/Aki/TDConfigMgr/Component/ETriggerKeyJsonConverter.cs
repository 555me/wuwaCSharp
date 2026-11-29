using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETriggerKeyJsonConverter : JsonConverter<ETriggerKey>
{
	public override ETriggerKey Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETriggerKey.Left;
		}
		return ETriggerKeyExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETriggerKey value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
