using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchResourceIdJsonConverter : JsonConverter<EDropCatchResourceId>
{
	public override EDropCatchResourceId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchResourceId.DropItem;
		}
		return EDropCatchResourceIdExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchResourceId value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
