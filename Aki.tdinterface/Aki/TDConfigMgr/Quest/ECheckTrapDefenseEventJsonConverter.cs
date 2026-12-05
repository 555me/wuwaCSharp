using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ECheckTrapDefenseEventJsonConverter : JsonConverter<ECheckTrapDefenseEvent>
{
	public override ECheckTrapDefenseEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECheckTrapDefenseEvent.MonsterKilled;
		}
		return ECheckTrapDefenseEventExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECheckTrapDefenseEvent value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
