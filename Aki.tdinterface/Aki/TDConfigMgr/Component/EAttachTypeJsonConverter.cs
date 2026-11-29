using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAttachTypeJsonConverter : JsonConverter<EAttachType>
{
	public override EAttachType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAttachType.Actor;
		}
		return EAttachTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAttachType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
