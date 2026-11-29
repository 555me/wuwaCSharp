using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMpcEffectParamTypeJsonConverter : JsonConverter<EMpcEffectParamType>
{
	public override EMpcEffectParamType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMpcEffectParamType.PostProcessVolumeCenterPosition;
		}
		return EMpcEffectParamTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMpcEffectParamType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
