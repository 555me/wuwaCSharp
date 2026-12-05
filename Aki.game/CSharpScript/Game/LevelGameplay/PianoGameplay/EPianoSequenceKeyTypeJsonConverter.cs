using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class EPianoSequenceKeyTypeJsonConverter : JsonConverter<EPianoSequenceKeyType>
{
	public override EPianoSequenceKeyType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPianoSequenceKeyType.ShowKey;
		}
		return EPianoSequenceKeyTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPianoSequenceKeyType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
