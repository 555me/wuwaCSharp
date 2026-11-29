using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchGameplayLeftMsgTypeJsonConverter : JsonConverter<EDropCatchGameplayLeftMsgType>
{
	public override EDropCatchGameplayLeftMsgType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchGameplayLeftMsgType.Gameplay;
		}
		return EDropCatchGameplayLeftMsgTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchGameplayLeftMsgType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
