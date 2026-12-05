using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchTextIdJsonConverter : JsonConverter<EDropCatchTextId>
{
	public override EDropCatchTextId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchTextId.TextScoreLevel;
		}
		return EDropCatchTextIdExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchTextId value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
