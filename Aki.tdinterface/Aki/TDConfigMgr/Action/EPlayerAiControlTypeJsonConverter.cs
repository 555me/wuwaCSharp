using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayerAiControlTypeJsonConverter : JsonConverter<EPlayerAiControlType>
{
	public override EPlayerAiControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerAiControlType.Enable;
		}
		return EPlayerAiControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerAiControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
