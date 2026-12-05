using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInhaledPerResultTypeJsonConverter : JsonConverter<EInhaledPerResultType>
{
	public override EInhaledPerResultType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInhaledPerResultType.DestroySelf;
		}
		return EInhaledPerResultTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInhaledPerResultType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
