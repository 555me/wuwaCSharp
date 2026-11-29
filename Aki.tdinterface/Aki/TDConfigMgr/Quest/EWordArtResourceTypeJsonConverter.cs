using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EWordArtResourceTypeJsonConverter : JsonConverter<EWordArtResourceType>
{
	public override EWordArtResourceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWordArtResourceType.Default;
		}
		return EWordArtResourceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWordArtResourceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
