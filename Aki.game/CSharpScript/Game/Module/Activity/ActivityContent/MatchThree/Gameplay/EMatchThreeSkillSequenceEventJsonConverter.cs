using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class EMatchThreeSkillSequenceEventJsonConverter : JsonConverter<EMatchThreeSkillSequenceEvent>
{
	public override EMatchThreeSkillSequenceEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMatchThreeSkillSequenceEvent.Up;
		}
		return EMatchThreeSkillSequenceEventExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMatchThreeSkillSequenceEvent value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
