using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public class EMatchThreePieceSequenceJsonConverter : JsonConverter<EMatchThreePieceSequence>
{
	public override EMatchThreePieceSequence Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMatchThreePieceSequence.Recolor;
		}
		return EMatchThreePieceSequenceExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMatchThreePieceSequence value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
