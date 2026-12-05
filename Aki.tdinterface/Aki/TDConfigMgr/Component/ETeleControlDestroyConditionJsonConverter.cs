using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETeleControlDestroyConditionJsonConverter : JsonConverter<ETeleControlDestroyCondition>
{
	public override ETeleControlDestroyCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETeleControlDestroyCondition.LetGo;
		}
		return ETeleControlDestroyConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETeleControlDestroyCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
