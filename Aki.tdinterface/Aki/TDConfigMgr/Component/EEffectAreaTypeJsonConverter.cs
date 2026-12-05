using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EEffectAreaTypeJsonConverter : JsonConverter<EEffectAreaType>
{
	public override EEffectAreaType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEffectAreaType.BuffArea;
		}
		return EEffectAreaTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEffectAreaType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
