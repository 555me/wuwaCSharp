using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESpecialItemProjectileTypeJsonConverter : JsonConverter<ESpecialItemProjectileType>
{
	public override ESpecialItemProjectileType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialItemProjectileType.Mascot;
		}
		return ESpecialItemProjectileTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialItemProjectileType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
