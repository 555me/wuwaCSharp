using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EExhibitItemTypeJsonConverter : JsonConverter<EExhibitItemType>
{
	public override EExhibitItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExhibitItemType.Phantom;
		}
		return EExhibitItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExhibitItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
