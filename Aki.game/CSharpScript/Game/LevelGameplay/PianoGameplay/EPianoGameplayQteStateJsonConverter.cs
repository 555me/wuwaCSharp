using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class EPianoGameplayQteStateJsonConverter : JsonConverter<EPianoGameplayQteState>
{
	public override EPianoGameplayQteState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPianoGameplayQteState.Idle;
		}
		return EPianoGameplayQteStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPianoGameplayQteState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
