using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESpawnConfigTypeJsonConverter : JsonConverter<ESpawnConfigType>
{
	public override ESpawnConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpawnConfigType.TemplateMatrix;
		}
		return ESpawnConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpawnConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
