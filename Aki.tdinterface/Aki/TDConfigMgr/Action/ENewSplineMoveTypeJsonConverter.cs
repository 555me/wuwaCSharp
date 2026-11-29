using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ENewSplineMoveTypeJsonConverter : JsonConverter<ENewSplineMoveType>
{
	public override ENewSplineMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENewSplineMoveType.FrontAxleTracking;
		}
		return ENewSplineMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENewSplineMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
