using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EBulletCreateConditionJsonConverter : JsonConverter<EBulletCreateCondition>
{
	public override EBulletCreateCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBulletCreateCondition.OnHit;
		}
		return EBulletCreateConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBulletCreateCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
