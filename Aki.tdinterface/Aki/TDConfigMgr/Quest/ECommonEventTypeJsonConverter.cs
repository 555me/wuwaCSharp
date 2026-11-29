using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ECommonEventTypeJsonConverter : JsonConverter<ECommonEventType>
{
	public override ECommonEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECommonEventType.VarValueChange;
		}
		return ECommonEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECommonEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
