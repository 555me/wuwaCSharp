using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlotModeJsonConverter : JsonConverter<EPlotMode>
{
	public override EPlotMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlotMode.LevelA;
		}
		return EPlotModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlotMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
