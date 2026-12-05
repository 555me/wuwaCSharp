using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESlideRailEndTypeJsonConverter : JsonConverter<ESlideRailEndType>
{
	public override ESlideRailEndType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESlideRailEndType.Player;
		}
		return ESlideRailEndTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESlideRailEndType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
