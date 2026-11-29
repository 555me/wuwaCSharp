using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAiGearStrategyJsonConverter : JsonConverter<EAiGearStrategy>
{
	public override EAiGearStrategy Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAiGearStrategy.RenjuStrategy;
		}
		return EAiGearStrategyExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAiGearStrategy value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
