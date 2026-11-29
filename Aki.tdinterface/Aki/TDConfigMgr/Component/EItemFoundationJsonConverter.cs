using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EItemFoundationJsonConverter : JsonConverter<EItemFoundation>
{
	public override EItemFoundation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EItemFoundation.CategoryMatching;
		}
		return EItemFoundationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EItemFoundation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
