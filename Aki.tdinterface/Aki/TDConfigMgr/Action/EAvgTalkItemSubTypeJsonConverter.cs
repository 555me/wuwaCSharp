using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAvgTalkItemSubTypeJsonConverter : JsonConverter<EAvgTalkItemSubType>
{
	public override EAvgTalkItemSubType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAvgTalkItemSubType.Dialog;
		}
		return EAvgTalkItemSubTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAvgTalkItemSubType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
