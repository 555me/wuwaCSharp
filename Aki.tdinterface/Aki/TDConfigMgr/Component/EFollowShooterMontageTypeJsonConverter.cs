using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFollowShooterMontageTypeJsonConverter : JsonConverter<EFollowShooterMontageType>
{
	public override EFollowShooterMontageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFollowShooterMontageType.Born;
		}
		return EFollowShooterMontageTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFollowShooterMontageType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
