using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class ERichTextTypeJsonConverter : JsonConverter<ERichTextType>
{
	public override ERichTextType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERichTextType.PlayerName;
		}
		return ERichTextTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERichTextType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
