using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETraceSplineOptionTypeJsonConverter : JsonConverter<ETraceSplineOptionType>
{
	public override ETraceSplineOptionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETraceSplineOptionType.Open;
		}
		return ETraceSplineOptionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETraceSplineOptionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
