using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class EMatchThreeSkillSequenceJsonConverter : JsonConverter<EMatchThreeSkillSequence>
{
	public override EMatchThreeSkillSequence Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMatchThreeSkillSequence.Ultimate;
		}
		return EMatchThreeSkillSequenceExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMatchThreeSkillSequence value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
