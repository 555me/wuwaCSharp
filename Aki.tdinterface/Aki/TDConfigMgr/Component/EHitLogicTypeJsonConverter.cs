using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EHitLogicTypeJsonConverter : JsonConverter<EHitLogicType>
{
	public override EHitLogicType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHitLogicType.ChangeNextState;
		}
		return EHitLogicTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHitLogicType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
