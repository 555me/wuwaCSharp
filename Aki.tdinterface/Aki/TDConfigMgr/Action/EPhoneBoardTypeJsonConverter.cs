using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPhoneBoardTypeJsonConverter : JsonConverter<EPhoneBoardType>
{
	public override EPhoneBoardType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhoneBoardType.MessageBoard;
		}
		return EPhoneBoardTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhoneBoardType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
