using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETalkEffectTypeJsonConverter : JsonConverter<ETalkEffectType>
{
	public override ETalkEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETalkEffectType.Effect;
		}
		return ETalkEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETalkEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
