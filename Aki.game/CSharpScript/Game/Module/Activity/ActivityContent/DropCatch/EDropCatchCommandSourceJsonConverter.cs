using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchCommandSourceJsonConverter : JsonConverter<EDropCatchCommandSource>
{
	public override EDropCatchCommandSource Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchCommandSource.Skill;
		}
		return EDropCatchCommandSourceExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchCommandSource value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
