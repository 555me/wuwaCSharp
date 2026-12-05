using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EExecClientBattleActionTypeJsonConverter : JsonConverter<EExecClientBattleActionType>
{
	public override EExecClientBattleActionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExecClientBattleActionType.SendTagEventToControlCharacter;
		}
		return EExecClientBattleActionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExecClientBattleActionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
