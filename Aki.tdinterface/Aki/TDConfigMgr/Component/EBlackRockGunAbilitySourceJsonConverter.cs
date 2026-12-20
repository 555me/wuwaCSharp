using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EBlackRockGunAbilitySourceJsonConverter : JsonConverter<EBlackRockGunAbilitySource>
{
	public override EBlackRockGunAbilitySource Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBlackRockGunAbilitySource.Entity;
		}
		return EBlackRockGunAbilitySourceExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBlackRockGunAbilitySource value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
