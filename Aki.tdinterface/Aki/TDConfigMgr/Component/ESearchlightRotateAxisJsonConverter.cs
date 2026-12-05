using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESearchlightRotateAxisJsonConverter : JsonConverter<ESearchlightRotateAxis>
{
	public override ESearchlightRotateAxis Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESearchlightRotateAxis.Yaw;
		}
		return ESearchlightRotateAxisExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESearchlightRotateAxis value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
