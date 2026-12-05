using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPhoneSystemInteractTypeJsonConverter : JsonConverter<EPhoneSystemInteractType>
{
	public override EPhoneSystemInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhoneSystemInteractType.SendPhoneMessage;
		}
		return EPhoneSystemInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhoneSystemInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
