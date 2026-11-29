using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotDefine_EAutoPilotResourceIdJsonConverter : JsonConverter<AutoPilotDefine.EAutoPilotResourceId>
{
	public override AutoPilotDefine.EAutoPilotResourceId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return AutoPilotDefine.EAutoPilotResourceId.AutoPilotNavBtn;
		}
		return AutoPilotDefine_EAutoPilotResourceIdExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, AutoPilotDefine.EAutoPilotResourceId value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
