using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPointGroupGenerateTypeJsonConverter : JsonConverter<EPointGroupGenerateType>
{
	public override EPointGroupGenerateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPointGroupGenerateType.Layer;
		}
		return EPointGroupGenerateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPointGroupGenerateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
