using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPromptStyleJsonConverter : JsonConverter<EPromptStyle>
{
	public override EPromptStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPromptStyle.Default;
		}
		return EPromptStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPromptStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
