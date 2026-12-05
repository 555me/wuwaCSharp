using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFlowTemplateTransitionEffectTypeJsonConverter : JsonConverter<EFlowTemplateTransitionEffectType>
{
	public override EFlowTemplateTransitionEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFlowTemplateTransitionEffectType.Blur;
		}
		return EFlowTemplateTransitionEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFlowTemplateTransitionEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
