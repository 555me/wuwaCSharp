using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESpecificDeadMonsterTypeJsonConverter : JsonConverter<ESpecificDeadMonsterType>
{
	public override ESpecificDeadMonsterType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecificDeadMonsterType.LastDead;
		}
		return ESpecificDeadMonsterTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecificDeadMonsterType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
