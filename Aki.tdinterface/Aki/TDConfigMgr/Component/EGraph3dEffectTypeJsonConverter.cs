using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGraph3dEffectTypeJsonConverter : JsonConverter<EGraph3dEffectType>
{
	public override EGraph3dEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGraph3dEffectType.FireBoxFish;
		}
		return EGraph3dEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGraph3dEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
