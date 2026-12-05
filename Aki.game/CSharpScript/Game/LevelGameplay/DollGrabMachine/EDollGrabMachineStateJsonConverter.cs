using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class EDollGrabMachineStateJsonConverter : JsonConverter<EDollGrabMachineState>
{
	public override EDollGrabMachineState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDollGrabMachineState.InActive;
		}
		return EDollGrabMachineStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDollGrabMachineState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
