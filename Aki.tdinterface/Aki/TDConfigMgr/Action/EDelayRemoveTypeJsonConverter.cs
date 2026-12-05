using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDelayRemoveTypeJsonConverter : JsonConverter<EDelayRemoveType>
{
	public override EDelayRemoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDelayRemoveType.DelayRemoveAfterSkillFinish;
		}
		return EDelayRemoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDelayRemoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
