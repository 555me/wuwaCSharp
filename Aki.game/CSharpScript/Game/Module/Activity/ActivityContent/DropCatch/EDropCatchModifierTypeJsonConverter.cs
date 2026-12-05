using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchModifierTypeJsonConverter : JsonConverter<EDropCatchModifierType>
{
	public override EDropCatchModifierType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchModifierType.Override;
		}
		return EDropCatchModifierTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchModifierType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
