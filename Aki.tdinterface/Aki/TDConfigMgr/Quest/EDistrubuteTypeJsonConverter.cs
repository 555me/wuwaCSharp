using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EDistrubuteTypeJsonConverter : JsonConverter<EDistrubuteType>
{
	public override EDistrubuteType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDistrubuteType.Interact;
		}
		return EDistrubuteTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDistrubuteType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
