using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETalkOptionConditionSystemJsonConverter : JsonConverter<ETalkOptionConditionSystem>
{
	public override ETalkOptionConditionSystem Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETalkOptionConditionSystem.SolarSchool;
		}
		return ETalkOptionConditionSystemExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETalkOptionConditionSystem value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
