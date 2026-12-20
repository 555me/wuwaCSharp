using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECameraSyncInvalidProcessJsonConverter : JsonConverter<ECameraSyncInvalidProcess>
{
	public override ECameraSyncInvalidProcess Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECameraSyncInvalidProcess.Reset;
		}
		return ECameraSyncInvalidProcessExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECameraSyncInvalidProcess value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
