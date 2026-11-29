using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EPhotographSubTargetTypeJsonConverter : JsonConverter<EPhotographSubTargetType>
{
	public override EPhotographSubTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhotographSubTargetType.SpecificRole;
		}
		return EPhotographSubTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhotographSubTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
