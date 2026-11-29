using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetBattleStateTypeJsonConverter : JsonConverter<ESetBattleStateType>
{
	public override ESetBattleStateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetBattleStateType.SetBattleTag;
		}
		return ESetBattleStateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetBattleStateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
