using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPullingFoundationJsonConverter : JsonConverter<EPullingFoundation>
{
	public override EPullingFoundation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPullingFoundation.CategoryMatching;
		}
		return EPullingFoundationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPullingFoundation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
