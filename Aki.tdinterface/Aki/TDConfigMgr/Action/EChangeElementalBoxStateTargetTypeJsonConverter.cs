using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EChangeElementalBoxStateTargetTypeJsonConverter : JsonConverter<EChangeElementalBoxStateTargetType>
{
	public override EChangeElementalBoxStateTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EChangeElementalBoxStateTargetType.Player;
		}
		return EChangeElementalBoxStateTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EChangeElementalBoxStateTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
