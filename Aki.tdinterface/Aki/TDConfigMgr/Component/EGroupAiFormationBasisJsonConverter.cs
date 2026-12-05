using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGroupAiFormationBasisJsonConverter : JsonConverter<EGroupAiFormationBasis>
{
	public override EGroupAiFormationBasis Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGroupAiFormationBasis.Spline;
		}
		return EGroupAiFormationBasisExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGroupAiFormationBasis value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
