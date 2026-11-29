using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.SolarSchool;

public class ESolarSchoolTextPlaceholderJsonConverter : JsonConverter<ESolarSchoolTextPlaceholder>
{
	public override ESolarSchoolTextPlaceholder Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESolarSchoolTextPlaceholder.None;
		}
		return ESolarSchoolTextPlaceholderExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESolarSchoolTextPlaceholder value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
