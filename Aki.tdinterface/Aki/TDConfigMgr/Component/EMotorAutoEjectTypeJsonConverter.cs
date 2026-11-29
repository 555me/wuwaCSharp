using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMotorAutoEjectTypeJsonConverter : JsonConverter<EMotorAutoEjectType>
{
	public override EMotorAutoEjectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorAutoEjectType.NextHook;
		}
		return EMotorAutoEjectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorAutoEjectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
