using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelScreenEffectCustomTypeJsonConverter : JsonConverter<EVisualNovelScreenEffectCustomType>
{
	public override EVisualNovelScreenEffectCustomType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelScreenEffectCustomType.BurstEye;
		}
		return EVisualNovelScreenEffectCustomTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelScreenEffectCustomType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
