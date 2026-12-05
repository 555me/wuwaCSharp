using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EOnlineParticipateRuleJsonConverter : JsonConverter<EOnlineParticipateRule>
{
	public override EOnlineParticipateRule Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOnlineParticipateRule.AnyPlayer;
		}
		return EOnlineParticipateRuleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOnlineParticipateRule value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
