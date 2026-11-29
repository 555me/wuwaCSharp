using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGearHitAffectTypeJsonConverter : JsonConverter<EGearHitAffectType>
{
	public override EGearHitAffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGearHitAffectType.ChangeNextState;
		}
		return EGearHitAffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGearHitAffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
