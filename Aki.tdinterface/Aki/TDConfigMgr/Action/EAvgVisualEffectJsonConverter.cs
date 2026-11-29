using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAvgVisualEffectJsonConverter : JsonConverter<EAvgVisualEffect>
{
	public override EAvgVisualEffect Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAvgVisualEffect.Default;
		}
		return EAvgVisualEffectExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAvgVisualEffect value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
