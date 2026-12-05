using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMoveMotionJsonConverter : JsonConverter<EMoveMotion>
{
	public override EMoveMotion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMoveMotion.UniformMotion;
		}
		return EMoveMotionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMoveMotion value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
