using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETetrisDirectionJsonConverter : JsonConverter<ETetrisDirection>
{
	public override ETetrisDirection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETetrisDirection.UpDown;
		}
		return ETetrisDirectionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETetrisDirection value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
