using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Ui.HotFix;

public class ERestartTipTypeJsonConverter : JsonConverter<ERestartTipType>
{
	public override ERestartTipType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERestartTipType.HotFixComplete;
		}
		return ERestartTipTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERestartTipType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
