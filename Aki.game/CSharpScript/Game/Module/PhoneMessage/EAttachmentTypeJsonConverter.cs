using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.PhoneMessage;

public class EAttachmentTypeJsonConverter : JsonConverter<EAttachmentType>
{
	public override EAttachmentType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAttachmentType.Image;
		}
		return EAttachmentTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAttachmentType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
