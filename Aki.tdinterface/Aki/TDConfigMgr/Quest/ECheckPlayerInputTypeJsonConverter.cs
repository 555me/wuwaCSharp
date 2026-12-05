using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ECheckPlayerInputTypeJsonConverter : JsonConverter<ECheckPlayerInputType>
{
	public override ECheckPlayerInputType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECheckPlayerInputType.PressButton;
		}
		return ECheckPlayerInputTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECheckPlayerInputType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
