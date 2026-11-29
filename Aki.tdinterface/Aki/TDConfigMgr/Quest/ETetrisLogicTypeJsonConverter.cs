using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETetrisLogicTypeJsonConverter : JsonConverter<ETetrisLogicType>
{
	public override ETetrisLogicType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETetrisLogicType.I块;
		}
		return ETetrisLogicTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETetrisLogicType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
