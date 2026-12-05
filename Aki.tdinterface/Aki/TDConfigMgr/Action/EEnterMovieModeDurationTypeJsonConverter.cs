using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEnterMovieModeDurationTypeJsonConverter : JsonConverter<EEnterMovieModeDurationType>
{
	public override EEnterMovieModeDurationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEnterMovieModeDurationType.BorderAnimFinished;
		}
		return EEnterMovieModeDurationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEnterMovieModeDurationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
