using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EHookTriggerTypeJsonConverter : JsonConverter<EHookTriggerType>
{
	public override EHookTriggerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHookTriggerType.Motor;
		}
		return EHookTriggerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHookTriggerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
