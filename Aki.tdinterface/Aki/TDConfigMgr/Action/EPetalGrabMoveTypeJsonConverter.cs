using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPetalGrabMoveTypeJsonConverter : JsonConverter<EPetalGrabMoveType>
{
	public override EPetalGrabMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPetalGrabMoveType.Linear;
		}
		return EPetalGrabMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPetalGrabMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
