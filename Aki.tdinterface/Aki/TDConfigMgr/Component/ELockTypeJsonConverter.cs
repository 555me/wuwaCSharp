using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELockTypeJsonConverter : JsonConverter<ELockType>
{
	public override ELockType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELockType.Default;
		}
		return ELockTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELockType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
