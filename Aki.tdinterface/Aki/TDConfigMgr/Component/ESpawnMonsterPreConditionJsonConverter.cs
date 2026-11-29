using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESpawnMonsterPreConditionJsonConverter : JsonConverter<ESpawnMonsterPreCondition>
{
	public override ESpawnMonsterPreCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpawnMonsterPreCondition.DependOnPreceding;
		}
		return ESpawnMonsterPreConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpawnMonsterPreCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
