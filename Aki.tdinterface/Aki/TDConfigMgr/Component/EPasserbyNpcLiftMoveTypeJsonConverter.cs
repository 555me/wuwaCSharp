using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPasserbyNpcLiftMoveTypeJsonConverter : JsonConverter<EPasserbyNpcLiftMoveType>
{
	public override EPasserbyNpcLiftMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
		}
		return EPasserbyNpcLiftMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPasserbyNpcLiftMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
