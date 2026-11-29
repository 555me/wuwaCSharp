using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetTeleControlTypeJsonConverter : JsonConverter<ESetTeleControlType>
{
	public override ESetTeleControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetTeleControlType.OpenGravity;
		}
		return ESetTeleControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetTeleControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
