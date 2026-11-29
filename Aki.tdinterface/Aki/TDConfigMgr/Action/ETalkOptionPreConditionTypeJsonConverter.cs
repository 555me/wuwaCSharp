using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETalkOptionPreConditionTypeJsonConverter : JsonConverter<ETalkOptionPreConditionType>
{
	public override ETalkOptionPreConditionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETalkOptionPreConditionType.PreOption;
		}
		return ETalkOptionPreConditionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETalkOptionPreConditionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
