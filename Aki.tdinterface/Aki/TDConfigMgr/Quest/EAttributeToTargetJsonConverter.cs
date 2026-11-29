using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EAttributeToTargetJsonConverter : JsonConverter<EAttributeToTarget>
{
	public override EAttributeToTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAttributeToTarget.Health;
		}
		return EAttributeToTargetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAttributeToTarget value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
