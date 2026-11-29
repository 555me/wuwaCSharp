using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EPlayerButtonTypeJsonConverter : JsonConverter<EPlayerButtonType>
{
	public override EPlayerButtonType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerButtonType.ChallengeAgain;
		}
		return EPlayerButtonTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerButtonType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
