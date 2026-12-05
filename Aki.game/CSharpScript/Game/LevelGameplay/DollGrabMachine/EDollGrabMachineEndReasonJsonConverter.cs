using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class EDollGrabMachineEndReasonJsonConverter : JsonConverter<EDollGrabMachineEndReason>
{
	public override EDollGrabMachineEndReason Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDollGrabMachineEndReason.TimeUp;
		}
		return EDollGrabMachineEndReasonExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDollGrabMachineEndReason value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
