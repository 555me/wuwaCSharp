using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESubScreenPushDirectionJsonConverter : JsonConverter<ESubScreenPushDirection>
{
	public override ESubScreenPushDirection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESubScreenPushDirection.Left;
		}
		return ESubScreenPushDirectionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESubScreenPushDirection value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
