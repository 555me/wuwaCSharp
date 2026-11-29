using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class ERoverActionSubViewTypeJsonConverter : JsonConverter<ERoverActionSubViewType>
{
	public override ERoverActionSubViewType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoverActionSubViewType.None;
		}
		return ERoverActionSubViewTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoverActionSubViewType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
