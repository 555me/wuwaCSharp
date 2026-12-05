using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EStopNewMoveWithSplineTypeJsonConverter : JsonConverter<EStopNewMoveWithSplineType>
{
	public override EStopNewMoveWithSplineType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EStopNewMoveWithSplineType.StopAtCurrentPos;
		}
		return EStopNewMoveWithSplineTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EStopNewMoveWithSplineType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
