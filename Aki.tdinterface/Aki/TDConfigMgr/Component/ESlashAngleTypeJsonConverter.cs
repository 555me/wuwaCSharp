using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESlashAngleTypeJsonConverter : JsonConverter<ESlashAngleType>
{
	public override ESlashAngleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESlashAngleType.Slash45;
		}
		return ESlashAngleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESlashAngleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
