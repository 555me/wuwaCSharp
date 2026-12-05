using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EElementalWellEntryTypeJsonConverter : JsonConverter<EElementalWellEntryType>
{
	public override EElementalWellEntryType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EElementalWellEntryType.Entry;
		}
		return EElementalWellEntryTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EElementalWellEntryType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
