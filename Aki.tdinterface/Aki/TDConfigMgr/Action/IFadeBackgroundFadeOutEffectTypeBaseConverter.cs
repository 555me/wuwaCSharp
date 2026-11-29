using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeOutEffectTypeBaseConverter : JsonConverter<IFadeBackgroundFadeOutEffectTypeBase>
{
	public override IFadeBackgroundFadeOutEffectTypeBase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IFadeBackgroundFadeOutEffectBlack>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		string text = value.GetString();
		if (!(text == "Black"))
		{
			if (text == "ScreenEffect")
			{
				return rootElement.Deserialize<IFadeBackgroundFadeOutEffectScreenEffect>(options);
			}
			return rootElement.Deserialize<IFadeBackgroundFadeOutEffectBlack>(options);
		}
		return rootElement.Deserialize<IFadeBackgroundFadeOutEffectBlack>(options);
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeOutEffectTypeBase value, JsonSerializerOptions options)
	{
		if (!(value is IFadeBackgroundFadeOutEffectBlack value2))
		{
			if (!(value is IFadeBackgroundFadeOutEffectScreenEffect value3))
			{
				throw new JsonException($"还未支持的变量类型:{value.GetType()}");
			}
			JsonSerializer.Serialize(writer, value3, options);
		}
		else
		{
			JsonSerializer.Serialize(writer, value2, options);
		}
	}
}
