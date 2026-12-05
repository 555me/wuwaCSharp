using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EWuWaGoGridRotationTypeJsonConverter : JsonConverter<EWuWaGoGridRotationType>
{
	public override EWuWaGoGridRotationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWuWaGoGridRotationType.Front;
		}
		return EWuWaGoGridRotationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWuWaGoGridRotationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
