using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlotModeUiStyleTypeJsonConverter : JsonConverter<EPlotModeUiStyleType>
{
	public override EPlotModeUiStyleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlotModeUiStyleType.LevelD;
		}
		return EPlotModeUiStyleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlotModeUiStyleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
