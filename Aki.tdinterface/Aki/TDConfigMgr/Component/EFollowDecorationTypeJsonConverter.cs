using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFollowDecorationTypeJsonConverter : JsonConverter<EFollowDecorationType>
{
	public override EFollowDecorationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFollowDecorationType.Chair;
		}
		return EFollowDecorationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFollowDecorationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
