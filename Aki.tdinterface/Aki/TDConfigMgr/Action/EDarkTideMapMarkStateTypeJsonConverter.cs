using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDarkTideMapMarkStateTypeJsonConverter : JsonConverter<EDarkTideMapMarkStateType>
{
	public override EDarkTideMapMarkStateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDarkTideMapMarkStateType.Hide;
		}
		return EDarkTideMapMarkStateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDarkTideMapMarkStateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
