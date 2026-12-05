using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EWordArtEffectiveTargetTypeJsonConverter : JsonConverter<EWordArtEffectiveTargetType>
{
	public override EWordArtEffectiveTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWordArtEffectiveTargetType.Number;
		}
		return EWordArtEffectiveTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWordArtEffectiveTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
