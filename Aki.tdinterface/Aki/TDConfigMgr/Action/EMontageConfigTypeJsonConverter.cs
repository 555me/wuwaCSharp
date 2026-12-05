using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMontageConfigTypeJsonConverter : JsonConverter<EMontageConfigType>
{
	public override EMontageConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMontageConfigType.Asset;
		}
		return EMontageConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMontageConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
