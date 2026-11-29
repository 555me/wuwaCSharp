using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EEnableSystemTypeJsonConverter : JsonConverter<EEnableSystemType>
{
	public override EEnableSystemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEnableSystemType.GradingSystem;
		}
		return EEnableSystemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEnableSystemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
