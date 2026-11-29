using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayMovieProgramSpecialConfigTypeJsonConverter : JsonConverter<EPlayMovieProgramSpecialConfigType>
{
	public override EPlayMovieProgramSpecialConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
		}
		return EPlayMovieProgramSpecialConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayMovieProgramSpecialConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
