using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMonsterCombatInteractionTypeJsonConverter : JsonConverter<EMonsterCombatInteractionType>
{
	public override EMonsterCombatInteractionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMonsterCombatInteractionType.WaterBoxStagnation;
		}
		return EMonsterCombatInteractionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMonsterCombatInteractionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
