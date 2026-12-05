using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMovieBackgroundTypeJsonConverter : JsonConverter<EMovieBackgroundType>
{
	public override EMovieBackgroundType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMovieBackgroundType.White;
		}
		return EMovieBackgroundTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMovieBackgroundType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
