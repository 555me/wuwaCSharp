using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESplineMovePatternJsonConverter : JsonConverter<ESplineMovePattern>
{
	public override ESplineMovePattern Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESplineMovePattern.PathLine;
		}
		return ESplineMovePatternExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESplineMovePattern value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
