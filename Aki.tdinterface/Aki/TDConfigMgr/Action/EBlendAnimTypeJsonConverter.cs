using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EBlendAnimTypeJsonConverter : JsonConverter<EBlendAnimType>
{
	public override EBlendAnimType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBlendAnimType.StateMachine;
		}
		return EBlendAnimTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBlendAnimType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
