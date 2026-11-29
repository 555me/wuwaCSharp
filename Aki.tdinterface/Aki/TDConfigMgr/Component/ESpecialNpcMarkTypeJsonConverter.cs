using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESpecialNpcMarkTypeJsonConverter : JsonConverter<ESpecialNpcMarkType>
{
	public override ESpecialNpcMarkType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialNpcMarkType.TrafficLight;
		}
		return ESpecialNpcMarkTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialNpcMarkType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
