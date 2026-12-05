using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENoiseRemovalBoarderShapeJsonConverter : JsonConverter<ENoiseRemovalBoarderShape>
{
	public override ENoiseRemovalBoarderShape Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENoiseRemovalBoarderShape.Box;
		}
		return ENoiseRemovalBoarderShapeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENoiseRemovalBoarderShape value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
