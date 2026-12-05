using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDetectBattleConditionTypeJsonConverter : JsonConverter<EDetectBattleConditionType>
{
	public override EDetectBattleConditionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDetectBattleConditionType.DetectBattleTag;
		}
		return EDetectBattleConditionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDetectBattleConditionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
