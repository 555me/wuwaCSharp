using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGroupAiCommunicateTypeJsonConverter : JsonConverter<EGroupAiCommunicateType>
{
	public override EGroupAiCommunicateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGroupAiCommunicateType.AddTag;
		}
		return EGroupAiCommunicateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGroupAiCommunicateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
