using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPasserbyNpcExitIntervalTypeJsonConverter : JsonConverter<EPasserbyNpcExitIntervalType>
{
	public override EPasserbyNpcExitIntervalType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPasserbyNpcExitIntervalType.PerNpcRandom;
		}
		return EPasserbyNpcExitIntervalTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPasserbyNpcExitIntervalType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
