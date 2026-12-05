using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EThrowMotionJsonConverter : JsonConverter<EThrowMotion>
{
	public override EThrowMotion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EThrowMotion.Projectile;
		}
		return EThrowMotionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EThrowMotion value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
