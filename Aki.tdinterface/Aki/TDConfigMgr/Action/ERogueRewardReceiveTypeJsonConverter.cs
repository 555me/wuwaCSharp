using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERogueRewardReceiveTypeJsonConverter : JsonConverter<ERogueRewardReceiveType>
{
	public override ERogueRewardReceiveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERogueRewardReceiveType.ReceiveByCount;
		}
		return ERogueRewardReceiveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERogueRewardReceiveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
