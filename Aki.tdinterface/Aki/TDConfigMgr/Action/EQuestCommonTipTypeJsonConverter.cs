using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EQuestCommonTipTypeJsonConverter : JsonConverter<EQuestCommonTipType>
{
	public override EQuestCommonTipType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQuestCommonTipType.Branch;
		}
		return EQuestCommonTipTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQuestCommonTipType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
