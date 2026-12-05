using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class EQteItemJsonConverter : JsonConverter<EQteItem>
{
	public override EQteItem Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQteItem.SingleClickItem;
		}
		return EQteItemExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQteItem value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
