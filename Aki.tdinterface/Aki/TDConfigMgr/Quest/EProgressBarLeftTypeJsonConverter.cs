using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EProgressBarLeftTypeJsonConverter : JsonConverter<EProgressBarLeftType>
{
	public override EProgressBarLeftType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EProgressBarLeftType.UseCount;
		}
		return EProgressBarLeftTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EProgressBarLeftType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
