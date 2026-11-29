using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETetrisPlayModeJsonConverter : JsonConverter<ETetrisPlayMode>
{
	public override ETetrisPlayMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETetrisPlayMode.Normal;
		}
		return ETetrisPlayModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETetrisPlayMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
