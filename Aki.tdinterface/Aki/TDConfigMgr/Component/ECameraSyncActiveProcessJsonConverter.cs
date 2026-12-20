using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECameraSyncActiveProcessJsonConverter : JsonConverter<ECameraSyncActiveProcess>
{
	public override ECameraSyncActiveProcess Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECameraSyncActiveProcess.AlignThenSync;
		}
		return ECameraSyncActiveProcessExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECameraSyncActiveProcess value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
