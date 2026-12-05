using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESpecialGamePlayConfigTypeJsonConverter : JsonConverter<ESpecialGamePlayConfigType>
{
	public override ESpecialGamePlayConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialGamePlayConfigType.Stalking;
		}
		return ESpecialGamePlayConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialGamePlayConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
