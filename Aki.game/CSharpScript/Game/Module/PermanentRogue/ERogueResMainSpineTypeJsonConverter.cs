using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.PermanentRogue;

public class ERogueResMainSpineTypeJsonConverter : JsonConverter<ERogueResMainSpineType>
{
	public override ERogueResMainSpineType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERogueResMainSpineType.Female;
		}
		return ERogueResMainSpineTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERogueResMainSpineType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
