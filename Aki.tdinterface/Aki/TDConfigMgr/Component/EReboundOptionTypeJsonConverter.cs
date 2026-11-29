using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EReboundOptionTypeJsonConverter : JsonConverter<EReboundOptionType>
{
	public override EReboundOptionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EReboundOptionType.ForwardFront;
		}
		return EReboundOptionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EReboundOptionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
