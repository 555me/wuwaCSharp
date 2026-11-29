using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFaceExpressionConfigTypeJsonConverter : JsonConverter<EFaceExpressionConfigType>
{
	public override EFaceExpressionConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFaceExpressionConfigType.Morph;
		}
		return EFaceExpressionConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFaceExpressionConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
