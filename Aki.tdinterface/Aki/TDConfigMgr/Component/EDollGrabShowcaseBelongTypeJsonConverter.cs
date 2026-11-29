using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDollGrabShowcaseBelongTypeJsonConverter : JsonConverter<EDollGrabShowcaseBelongType>
{
	public override EDollGrabShowcaseBelongType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDollGrabShowcaseBelongType.LandOfXuanfang;
		}
		return EDollGrabShowcaseBelongTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDollGrabShowcaseBelongType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
