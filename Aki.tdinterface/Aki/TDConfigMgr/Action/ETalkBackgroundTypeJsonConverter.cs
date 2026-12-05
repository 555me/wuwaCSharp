using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETalkBackgroundTypeJsonConverter : JsonConverter<ETalkBackgroundType>
{
	public override ETalkBackgroundType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETalkBackgroundType.Clean;
		}
		return ETalkBackgroundTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETalkBackgroundType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
