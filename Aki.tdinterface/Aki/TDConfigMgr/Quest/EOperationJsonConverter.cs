using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EOperationJsonConverter : JsonConverter<EOperation>
{
	public override EOperation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOperation.DisableHLOD;
		}
		return EOperationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOperation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
