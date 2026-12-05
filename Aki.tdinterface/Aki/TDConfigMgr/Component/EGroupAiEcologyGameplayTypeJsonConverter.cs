using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGroupAiEcologyGameplayTypeJsonConverter : JsonConverter<EGroupAiEcologyGameplayType>
{
	public override EGroupAiEcologyGameplayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGroupAiEcologyGameplayType.FloatParade;
		}
		return EGroupAiEcologyGameplayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGroupAiEcologyGameplayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
