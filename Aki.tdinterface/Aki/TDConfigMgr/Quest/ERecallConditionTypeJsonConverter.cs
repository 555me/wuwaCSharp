using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERecallConditionTypeJsonConverter : JsonConverter<ERecallConditionType>
{
	public override ERecallConditionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERecallConditionType.ByEntityType;
		}
		return ERecallConditionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERecallConditionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
