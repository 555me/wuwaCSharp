using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELevelAIBehaviourTypeJsonConverter : JsonConverter<ELevelAIBehaviourType>
{
	public override ELevelAIBehaviourType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELevelAIBehaviourType.Spline;
		}
		return ELevelAIBehaviourTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELevelAIBehaviourType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
