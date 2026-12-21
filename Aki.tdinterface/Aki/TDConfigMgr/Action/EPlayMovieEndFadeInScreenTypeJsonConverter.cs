using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayMovieEndFadeInScreenTypeJsonConverter : JsonConverter<EPlayMovieEndFadeInScreenType>
{
	public override EPlayMovieEndFadeInScreenType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayMovieEndFadeInScreenType.Black;
		}
		return EPlayMovieEndFadeInScreenTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayMovieEndFadeInScreenType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
