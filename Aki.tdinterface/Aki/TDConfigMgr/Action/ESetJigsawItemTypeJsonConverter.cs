using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetJigsawItemTypeJsonConverter : JsonConverter<ESetJigsawItemType>
{
	public override ESetJigsawItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetJigsawItemType.MoveJigsawItem;
		}
		return ESetJigsawItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetJigsawItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
