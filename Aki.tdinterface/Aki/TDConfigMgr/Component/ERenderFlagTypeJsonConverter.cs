using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ERenderFlagTypeJsonConverter : JsonConverter<ERenderFlagType>
{
	public override ERenderFlagType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERenderFlagType.Fog;
		}
		return ERenderFlagTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERenderFlagType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
