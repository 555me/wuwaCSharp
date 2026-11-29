using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMp4BackgroundColorJsonConverter : JsonConverter<EMp4BackgroundColor>
{
	public override EMp4BackgroundColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMp4BackgroundColor.Black;
		}
		return EMp4BackgroundColorExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMp4BackgroundColor value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
