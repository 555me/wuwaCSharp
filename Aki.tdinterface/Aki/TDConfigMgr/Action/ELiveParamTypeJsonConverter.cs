using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveParamTypeJsonConverter : JsonConverter<ELiveParamType>
{
	public override ELiveParamType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveParamType.Heat;
		}
		return ELiveParamTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveParamType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
