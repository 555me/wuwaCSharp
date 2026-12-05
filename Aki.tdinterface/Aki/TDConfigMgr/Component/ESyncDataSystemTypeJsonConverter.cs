using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESyncDataSystemTypeJsonConverter : JsonConverter<ESyncDataSystemType>
{
	public override ESyncDataSystemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESyncDataSystemType.MotorRacing;
		}
		return ESyncDataSystemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESyncDataSystemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
