using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPhoneMessageTypeJsonConverter : JsonConverter<EPhoneMessageType>
{
	public override EPhoneMessageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhoneMessageType.Voice;
		}
		return EPhoneMessageTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhoneMessageType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
