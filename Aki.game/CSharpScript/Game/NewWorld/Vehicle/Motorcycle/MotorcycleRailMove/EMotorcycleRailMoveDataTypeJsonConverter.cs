using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public class EMotorcycleRailMoveDataTypeJsonConverter : JsonConverter<EMotorcycleRailMoveDataType>
{
	public override EMotorcycleRailMoveDataType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorcycleRailMoveDataType.AccelerateAlongRail;
		}
		return EMotorcycleRailMoveDataTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorcycleRailMoveDataType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
