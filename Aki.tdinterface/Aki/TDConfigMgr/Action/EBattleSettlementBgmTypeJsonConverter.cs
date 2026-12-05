using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EBattleSettlementBgmTypeJsonConverter : JsonConverter<EBattleSettlementBgmType>
{
	public override EBattleSettlementBgmType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBattleSettlementBgmType.BattleSoundWave;
		}
		return EBattleSettlementBgmTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBattleSettlementBgmType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
