using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay;

public class ELevelGeneralConditionJsonConverter : JsonConverter<ELevelGeneralCondition>
{
	public override ELevelGeneralCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELevelGeneralCondition.DistanceLess;
		}
		return ELevelGeneralConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELevelGeneralCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
