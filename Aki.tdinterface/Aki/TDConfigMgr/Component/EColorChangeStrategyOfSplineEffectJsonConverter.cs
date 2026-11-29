using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EColorChangeStrategyOfSplineEffectJsonConverter : JsonConverter<EColorChangeStrategyOfSplineEffect>
{
	public override EColorChangeStrategyOfSplineEffect Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EColorChangeStrategyOfSplineEffect.RGB;
		}
		return EColorChangeStrategyOfSplineEffectExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EColorChangeStrategyOfSplineEffect value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
