using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class EMorningSpecialAnimStateJsonConverter : JsonConverter<EMorningSpecialAnimState>
{
	public override EMorningSpecialAnimState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMorningSpecialAnimState.IdleNothingLeft;
		}
		return EMorningSpecialAnimStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMorningSpecialAnimState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
