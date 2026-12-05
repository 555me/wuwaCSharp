using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPasserbyNpcExitTimingTypeJsonConverter : JsonConverter<EPasserbyNpcExitTimingType>
{
	public override EPasserbyNpcExitTimingType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPasserbyNpcExitTimingType.LiftStop;
		}
		return EPasserbyNpcExitTimingTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPasserbyNpcExitTimingType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
