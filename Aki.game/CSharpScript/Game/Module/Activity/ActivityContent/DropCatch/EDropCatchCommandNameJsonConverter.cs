using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchCommandNameJsonConverter : JsonConverter<EDropCatchCommandName>
{
	public override EDropCatchCommandName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchCommandName.SpawnDropItem;
		}
		return EDropCatchCommandNameExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchCommandName value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
