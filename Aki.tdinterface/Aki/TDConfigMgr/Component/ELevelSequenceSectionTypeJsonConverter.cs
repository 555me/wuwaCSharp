using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELevelSequenceSectionTypeJsonConverter : JsonConverter<ELevelSequenceSectionType>
{
	public override ELevelSequenceSectionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELevelSequenceSectionType.Mark;
		}
		return ELevelSequenceSectionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELevelSequenceSectionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
