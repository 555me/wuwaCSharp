using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EPhoneMessageProgressTypeJsonConverter : JsonConverter<EPhoneMessageProgressType>
{
	public override EPhoneMessageProgressType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhoneMessageProgressType.CompleteMessage;
		}
		return EPhoneMessageProgressTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhoneMessageProgressType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
