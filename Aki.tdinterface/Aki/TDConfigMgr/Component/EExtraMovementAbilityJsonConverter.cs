using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EExtraMovementAbilityJsonConverter : JsonConverter<EExtraMovementAbility>
{
	public override EExtraMovementAbility Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExtraMovementAbility.Diving;
		}
		return EExtraMovementAbilityExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExtraMovementAbility value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
