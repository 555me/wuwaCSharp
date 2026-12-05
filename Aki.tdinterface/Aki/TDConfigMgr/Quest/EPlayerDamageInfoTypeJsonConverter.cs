using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EPlayerDamageInfoTypeJsonConverter : JsonConverter<EPlayerDamageInfoType>
{
	public override EPlayerDamageInfoType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerDamageInfoType.DamagePoint;
		}
		return EPlayerDamageInfoTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerDamageInfoType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
