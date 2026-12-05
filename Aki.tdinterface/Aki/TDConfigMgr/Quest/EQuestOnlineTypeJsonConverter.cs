using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EQuestOnlineTypeJsonConverter : JsonConverter<EQuestOnlineType>
{
	public override EQuestOnlineType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQuestOnlineType.SingleHangUpOnline;
		}
		return EQuestOnlineTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQuestOnlineType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
