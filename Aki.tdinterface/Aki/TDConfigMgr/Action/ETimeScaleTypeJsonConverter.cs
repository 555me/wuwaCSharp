using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETimeScaleTypeJsonConverter : JsonConverter<ETimeScaleType>
{
	public override ETimeScaleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETimeScaleType.Global;
		}
		return ETimeScaleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETimeScaleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
