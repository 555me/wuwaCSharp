using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELookAtInvalidProcessJsonConverter : JsonConverter<ELookAtInvalidProcess>
{
	public override ELookAtInvalidProcess Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELookAtInvalidProcess.Reset;
		}
		return ELookAtInvalidProcessExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELookAtInvalidProcess value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
