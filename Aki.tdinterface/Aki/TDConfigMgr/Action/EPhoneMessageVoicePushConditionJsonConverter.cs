using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPhoneMessageVoicePushConditionJsonConverter : JsonConverter<EPhoneMessageVoicePushCondition>
{
	public override EPhoneMessageVoicePushCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhoneMessageVoicePushCondition.PlayVoice;
		}
		return EPhoneMessageVoicePushConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhoneMessageVoicePushCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
