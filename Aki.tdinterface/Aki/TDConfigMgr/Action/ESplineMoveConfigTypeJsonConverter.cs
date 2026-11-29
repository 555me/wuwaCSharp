using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESplineMoveConfigTypeJsonConverter : JsonConverter<ESplineMoveConfigType>
{
	public override ESplineMoveConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESplineMoveConfigType.Open;
		}
		return ESplineMoveConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESplineMoveConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
