using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientEventTargetJsonConverter : JsonConverter<EClientEventTarget>
{
	public override EClientEventTarget Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientEventTarget.Self;
		}
		return EClientEventTargetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientEventTarget value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
