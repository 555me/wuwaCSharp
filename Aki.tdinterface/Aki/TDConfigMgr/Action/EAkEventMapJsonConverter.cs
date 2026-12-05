using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAkEventMapJsonConverter : JsonConverter<EAkEventMap>
{
	public override EAkEventMap Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAkEventMap.PlayMapMusic;
		}
		return EAkEventMapExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAkEventMap value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
