using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EHookLockScreenDetectTypeJsonConverter : JsonConverter<EHookLockScreenDetectType>
{
	public override EHookLockScreenDetectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHookLockScreenDetectType.CentralEllipse;
		}
		return EHookLockScreenDetectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHookLockScreenDetectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
