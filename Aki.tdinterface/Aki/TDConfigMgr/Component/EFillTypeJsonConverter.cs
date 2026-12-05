using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFillTypeJsonConverter : JsonConverter<EFillType>
{
	public override EFillType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFillType.Fixed;
		}
		return EFillTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFillType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
