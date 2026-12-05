using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EElementalOpTypeJsonConverter : JsonConverter<EElementalOpType>
{
	public override EElementalOpType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EElementalOpType.Grant;
		}
		return EElementalOpTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EElementalOpType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
