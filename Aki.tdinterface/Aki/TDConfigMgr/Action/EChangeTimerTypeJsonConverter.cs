using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EChangeTimerTypeJsonConverter : JsonConverter<EChangeTimerType>
{
	public override EChangeTimerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EChangeTimerType.Add;
		}
		return EChangeTimerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EChangeTimerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
