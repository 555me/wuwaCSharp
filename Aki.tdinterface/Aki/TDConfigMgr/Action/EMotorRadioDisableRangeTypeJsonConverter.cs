using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMotorRadioDisableRangeTypeJsonConverter : JsonConverter<EMotorRadioDisableRangeType>
{
	public override EMotorRadioDisableRangeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorRadioDisableRangeType.ByAreaId;
		}
		return EMotorRadioDisableRangeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorRadioDisableRangeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
