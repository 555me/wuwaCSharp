using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EWuWaGoEntityTypeJsonConverter : JsonConverter<EWuWaGoEntityType>
{
	public override EWuWaGoEntityType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWuWaGoEntityType.LevelCenter;
		}
		return EWuWaGoEntityTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWuWaGoEntityType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
