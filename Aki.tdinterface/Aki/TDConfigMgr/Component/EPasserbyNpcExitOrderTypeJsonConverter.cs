using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPasserbyNpcExitOrderTypeJsonConverter : JsonConverter<EPasserbyNpcExitOrderType>
{
	public override EPasserbyNpcExitOrderType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPasserbyNpcExitOrderType.NearSplineStartFirst;
		}
		return EPasserbyNpcExitOrderTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPasserbyNpcExitOrderType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
