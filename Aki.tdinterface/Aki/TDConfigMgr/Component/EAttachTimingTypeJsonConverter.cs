using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAttachTimingTypeJsonConverter : JsonConverter<EAttachTimingType>
{
	public override EAttachTimingType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAttachTimingType.Default;
		}
		return EAttachTimingTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAttachTimingType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
