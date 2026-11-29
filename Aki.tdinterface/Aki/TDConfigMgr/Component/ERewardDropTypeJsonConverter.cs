using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ERewardDropTypeJsonConverter : JsonConverter<ERewardDropType>
{
	public override ERewardDropType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERewardDropType.Death;
		}
		return ERewardDropTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERewardDropType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
