using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAiEventTypeJsonConverter : JsonConverter<EAiEventType>
{
	public override EAiEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAiEventType.CatAndDogPlayFlow;
		}
		return EAiEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAiEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
