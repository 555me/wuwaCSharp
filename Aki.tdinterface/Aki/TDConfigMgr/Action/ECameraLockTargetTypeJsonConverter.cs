using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECameraLockTargetTypeJsonConverter : JsonConverter<ECameraLockTargetType>
{
	public override ECameraLockTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECameraLockTargetType.TargetPosition;
		}
		return ECameraLockTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECameraLockTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
