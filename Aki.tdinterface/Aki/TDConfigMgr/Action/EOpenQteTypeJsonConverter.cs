using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EOpenQteTypeJsonConverter : JsonConverter<EOpenQteType>
{
	public override EOpenQteType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOpenQteType.PanelQte;
		}
		return EOpenQteTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOpenQteType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
