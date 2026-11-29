using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EHighlightTypeJsonConverter : JsonConverter<EHighlightType>
{
	public override EHighlightType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHighlightType.CommonWhite;
		}
		return EHighlightTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHighlightType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
