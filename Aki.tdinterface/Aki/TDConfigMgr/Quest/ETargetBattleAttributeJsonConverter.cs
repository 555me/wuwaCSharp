using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETargetBattleAttributeJsonConverter : JsonConverter<ETargetBattleAttribute>
{
	public override ETargetBattleAttribute Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETargetBattleAttribute.Player;
		}
		return ETargetBattleAttributeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETargetBattleAttribute value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
