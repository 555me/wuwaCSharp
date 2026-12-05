using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECharacterMoveToPointTypeJsonConverter : JsonConverter<ECharacterMoveToPointType>
{
	public override ECharacterMoveToPointType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECharacterMoveToPointType.Walk;
		}
		return ECharacterMoveToPointTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECharacterMoveToPointType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
