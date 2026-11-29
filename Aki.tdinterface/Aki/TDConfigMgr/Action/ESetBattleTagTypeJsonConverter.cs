using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetBattleTagTypeJsonConverter : JsonConverter<ESetBattleTagType>
{
	public override ESetBattleTagType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetBattleTagType.BattleMonsterLanding;
		}
		return ESetBattleTagTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetBattleTagType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
