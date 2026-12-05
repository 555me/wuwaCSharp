using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ERefreshRuleJsonConverter : JsonConverter<ERefreshRule>
{
	public override ERefreshRule Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERefreshRule.CD;
		}
		return ERefreshRuleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERefreshRule value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
