using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESubScreenInitDataTypeJsonConverter : JsonConverter<ESubScreenInitDataType>
{
	public override ESubScreenInitDataType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESubScreenInitDataType.Preset;
		}
		return ESubScreenInitDataTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESubScreenInitDataType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
