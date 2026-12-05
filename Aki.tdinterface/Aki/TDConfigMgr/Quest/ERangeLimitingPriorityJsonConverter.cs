using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERangeLimitingPriorityJsonConverter : JsonConverter<ERangeLimitingPriority>
{
	public override ERangeLimitingPriority Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERangeLimitingPriority.Low;
		}
		return ERangeLimitingPriorityExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERangeLimitingPriority value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
