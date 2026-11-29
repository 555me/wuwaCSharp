using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELimitPlayOperationJsonConverter : JsonConverter<ELimitPlayOperation>
{
	public override ELimitPlayOperation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELimitPlayOperation.AllowCamera;
		}
		return ELimitPlayOperationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELimitPlayOperation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
