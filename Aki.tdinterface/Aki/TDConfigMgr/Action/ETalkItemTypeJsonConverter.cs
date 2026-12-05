using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETalkItemTypeJsonConverter : JsonConverter<ETalkItemType>
{
	public override ETalkItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETalkItemType.Talk;
		}
		return ETalkItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETalkItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
