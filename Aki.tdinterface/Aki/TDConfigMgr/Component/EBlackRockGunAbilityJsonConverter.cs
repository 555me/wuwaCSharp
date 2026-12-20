using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EBlackRockGunAbilityJsonConverter : JsonConverter<EBlackRockGunAbility>
{
	public override EBlackRockGunAbility Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBlackRockGunAbility.Move;
		}
		return EBlackRockGunAbilityExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBlackRockGunAbility value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
