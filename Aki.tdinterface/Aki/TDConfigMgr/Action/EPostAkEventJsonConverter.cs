using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPostAkEventJsonConverter : JsonConverter<EPostAkEvent>
{
	public override EPostAkEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPostAkEvent.Global;
		}
		return EPostAkEventExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPostAkEvent value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
