using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESystemTypeJsonConverter : JsonConverter<ESystemType>
{
	public override ESystemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESystemType.Shop;
		}
		return ESystemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESystemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
