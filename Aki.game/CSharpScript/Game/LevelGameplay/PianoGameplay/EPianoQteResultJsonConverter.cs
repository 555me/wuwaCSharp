using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public class EPianoQteResultJsonConverter : JsonConverter<EPianoQteResult>
{
	public override EPianoQteResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPianoQteResult.Success;
		}
		return EPianoQteResultExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPianoQteResult value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
