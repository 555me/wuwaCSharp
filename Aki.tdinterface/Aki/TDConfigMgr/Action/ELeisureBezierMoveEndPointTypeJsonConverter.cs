using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELeisureBezierMoveEndPointTypeJsonConverter : JsonConverter<ELeisureBezierMoveEndPointType>
{
	public override ELeisureBezierMoveEndPointType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELeisureBezierMoveEndPointType.Relative;
		}
		return ELeisureBezierMoveEndPointTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELeisureBezierMoveEndPointType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
