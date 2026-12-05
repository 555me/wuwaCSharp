using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EExecBattleActionTypeJsonConverter : JsonConverter<EExecBattleActionType>
{
	public override EExecBattleActionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExecBattleActionType.SetBattleTags;
		}
		return EExecBattleActionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExecBattleActionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
