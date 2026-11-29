using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPasserbyNpcMoveTypeJsonConverter : JsonConverter<EPasserbyNpcMoveType>
{
	public override EPasserbyNpcMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPasserbyNpcMoveType.Spline;
		}
		return EPasserbyNpcMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPasserbyNpcMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
