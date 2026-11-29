using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPreprocessOperationJsonConverter : JsonConverter<EPreprocessOperation>
{
	public override EPreprocessOperation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPreprocessOperation.FloatingSubtitleLanguageDiff;
		}
		return EPreprocessOperationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPreprocessOperation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
