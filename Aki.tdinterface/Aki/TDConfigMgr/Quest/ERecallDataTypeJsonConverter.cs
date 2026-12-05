using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERecallDataTypeJsonConverter : JsonConverter<ERecallDataType>
{
	public override ERecallDataType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERecallDataType.LevelPlay;
		}
		return ERecallDataTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERecallDataType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
