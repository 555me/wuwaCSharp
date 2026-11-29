using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEntityDecorationTypeJsonConverter : JsonConverter<EEntityDecorationType>
{
	public override EEntityDecorationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEntityDecorationType.Add;
		}
		return EEntityDecorationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEntityDecorationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
