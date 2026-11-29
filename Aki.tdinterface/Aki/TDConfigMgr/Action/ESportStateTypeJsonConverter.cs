using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESportStateTypeJsonConverter : JsonConverter<ESportStateType>
{
	public override ESportStateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESportStateType.Slide;
		}
		return ESportStateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESportStateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
