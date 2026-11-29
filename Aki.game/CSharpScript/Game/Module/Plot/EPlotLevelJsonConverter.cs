using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Plot;

public class EPlotLevelJsonConverter : JsonConverter<EPlotLevel>
{
	public override EPlotLevel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlotLevel.LevelA;
		}
		return EPlotLevelExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlotLevel value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
