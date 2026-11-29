using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETimeStampTypeJsonConverter : JsonConverter<ETimeStampType>
{
	public override ETimeStampType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETimeStampType.DungeonBegin;
		}
		return ETimeStampTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETimeStampType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
