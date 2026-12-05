using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESplineMoveTargetTypeJsonConverter : JsonConverter<ESplineMoveTargetType>
{
	public override ESplineMoveTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESplineMoveTargetType.Entity;
		}
		return ESplineMoveTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESplineMoveTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
