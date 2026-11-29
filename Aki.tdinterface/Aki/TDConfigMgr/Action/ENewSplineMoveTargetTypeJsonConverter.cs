using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ENewSplineMoveTargetTypeJsonConverter : JsonConverter<ENewSplineMoveTargetType>
{
	public override ENewSplineMoveTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENewSplineMoveTargetType.Player;
		}
		return ENewSplineMoveTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENewSplineMoveTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
