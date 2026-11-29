using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDarkTideDropItemTypeJsonConverter : JsonConverter<EDarkTideDropItemType>
{
	public override EDarkTideDropItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDarkTideDropItemType.Item;
		}
		return EDarkTideDropItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDarkTideDropItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
