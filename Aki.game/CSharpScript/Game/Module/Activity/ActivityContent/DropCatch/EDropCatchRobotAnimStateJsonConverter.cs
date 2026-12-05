using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchRobotAnimStateJsonConverter : JsonConverter<EDropCatchRobotAnimState>
{
	public override EDropCatchRobotAnimState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchRobotAnimState.HappyLeft;
		}
		return EDropCatchRobotAnimStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchRobotAnimState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
