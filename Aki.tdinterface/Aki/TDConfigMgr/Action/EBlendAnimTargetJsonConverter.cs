using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EBlendAnimTargetJsonConverter : JsonConverter<EBlendAnimTarget>
{
	public override EBlendAnimTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBlendAnimTarget.Player;
		}
		return EBlendAnimTargetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBlendAnimTarget value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
