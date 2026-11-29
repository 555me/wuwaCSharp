using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELoopStateTypeJsonConverter : JsonConverter<ELoopStateType>
{
	public override ELoopStateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELoopStateType.Prev;
		}
		return ELoopStateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELoopStateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
