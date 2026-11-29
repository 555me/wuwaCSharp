using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPortalTypeJsonConverter : JsonConverter<EPortalType>
{
	public override EPortalType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPortalType.Static;
		}
		return EPortalTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPortalType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
