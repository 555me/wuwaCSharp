using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPathDrivenActorMoveTypeJsonConverter : JsonConverter<EPathDrivenActorMoveType>
{
	public override EPathDrivenActorMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPathDrivenActorMoveType.Spline;
		}
		return EPathDrivenActorMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPathDrivenActorMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
