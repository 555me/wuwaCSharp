using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EFlagChallengeSystemVarTypeJsonConverter : JsonConverter<EFlagChallengeSystemVarType>
{
	public override EFlagChallengeSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFlagChallengeSystemVarType.IsCompleted;
		}
		return EFlagChallengeSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFlagChallengeSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
