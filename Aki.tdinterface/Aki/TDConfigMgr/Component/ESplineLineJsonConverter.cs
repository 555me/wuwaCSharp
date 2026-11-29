using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESplineLineJsonConverter : JsonConverter<ESplineLine>
{
	public override ESplineLine Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESplineLine.Linear;
		}
		return ESplineLineExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESplineLine value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
