using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERogueTowerTrialSystemVarTypeJsonConverter : JsonConverter<ERogueTowerTrialSystemVarType>
{
	public override ERogueTowerTrialSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERogueTowerTrialSystemVarType.KillBoss1;
		}
		return ERogueTowerTrialSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERogueTowerTrialSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
