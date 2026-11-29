using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMovieCameraTypeJsonConverter : JsonConverter<EMovieCameraType>
{
	public override EMovieCameraType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMovieCameraType.Common;
		}
		return EMovieCameraTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMovieCameraType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
