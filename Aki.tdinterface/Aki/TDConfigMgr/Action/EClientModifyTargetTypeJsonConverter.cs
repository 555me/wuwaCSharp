using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientModifyTargetTypeJsonConverter : JsonConverter<EClientModifyTargetType>
{
	public override EClientModifyTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientModifyTargetType.Self;
		}
		return EClientModifyTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientModifyTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
