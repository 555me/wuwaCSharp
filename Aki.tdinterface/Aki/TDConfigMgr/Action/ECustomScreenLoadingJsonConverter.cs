using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECustomScreenLoadingJsonConverter : JsonConverter<ECustomScreenLoading>
{
	public override ECustomScreenLoading Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECustomScreenLoading.Cyberpunk;
		}
		return ECustomScreenLoadingExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECustomScreenLoading value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
