using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESimpleGameplayTypeJsonConverter : JsonConverter<ESimpleGameplayType>
{
	public override ESimpleGameplayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESimpleGameplayType.Cipher;
		}
		return ESimpleGameplayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESimpleGameplayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
