using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EStateRepPerfTypeJsonConverter : JsonConverter<EStateRepPerfType>
{
	public override EStateRepPerfType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EStateRepPerfType.SkillId;
		}
		return EStateRepPerfTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EStateRepPerfType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
