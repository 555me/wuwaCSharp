using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELiftBuffTypeJsonConverter : JsonConverter<ELiftBuffType>
{
	public override ELiftBuffType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiftBuffType.DefaultLiftBuff;
		}
		return ELiftBuffTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiftBuffType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
