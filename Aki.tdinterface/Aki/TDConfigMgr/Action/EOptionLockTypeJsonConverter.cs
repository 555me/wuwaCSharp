using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EOptionLockTypeJsonConverter : JsonConverter<EOptionLockType>
{
	public override EOptionLockType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOptionLockType.OnMotor;
		}
		return EOptionLockTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOptionLockType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
