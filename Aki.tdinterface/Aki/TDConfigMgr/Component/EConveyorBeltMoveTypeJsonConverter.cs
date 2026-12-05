using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EConveyorBeltMoveTypeJsonConverter : JsonConverter<EConveyorBeltMoveType>
{
	public override EConveyorBeltMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EConveyorBeltMoveType.FixSpeed;
		}
		return EConveyorBeltMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EConveyorBeltMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
