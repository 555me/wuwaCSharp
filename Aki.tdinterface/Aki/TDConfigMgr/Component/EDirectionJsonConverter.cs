using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDirectionJsonConverter : JsonConverter<EDirection>
{
	public override EDirection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDirection.Right;
		}
		return EDirectionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDirection value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
