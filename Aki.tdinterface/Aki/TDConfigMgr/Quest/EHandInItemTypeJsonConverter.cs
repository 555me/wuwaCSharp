using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EHandInItemTypeJsonConverter : JsonConverter<EHandInItemType>
{
	public override EHandInItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHandInItemType.ItemIds;
		}
		return EHandInItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHandInItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
