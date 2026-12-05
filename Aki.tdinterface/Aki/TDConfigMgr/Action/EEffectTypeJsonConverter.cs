using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEffectTypeJsonConverter : JsonConverter<EEffectType>
{
	public override EEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEffectType.Effect;
		}
		return EEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
