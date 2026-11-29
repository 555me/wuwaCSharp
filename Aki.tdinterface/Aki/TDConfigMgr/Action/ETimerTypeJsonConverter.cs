using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETimerTypeJsonConverter : JsonConverter<ETimerType>
{
	public override ETimerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETimerType.CountDownChallenge;
		}
		return ETimerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETimerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
