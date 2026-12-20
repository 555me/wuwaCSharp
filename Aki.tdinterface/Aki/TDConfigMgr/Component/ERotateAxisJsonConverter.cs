using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ERotateAxisJsonConverter : JsonConverter<ERotateAxis>
{
	public override ERotateAxis Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERotateAxis.Yaw;
		}
		return ERotateAxisExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERotateAxis value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
