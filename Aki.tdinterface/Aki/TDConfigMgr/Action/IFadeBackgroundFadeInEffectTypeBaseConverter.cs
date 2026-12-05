using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeInEffectTypeBaseConverter : JsonConverter<IFadeBackgroundFadeInEffectTypeBase>
{
	public override IFadeBackgroundFadeInEffectTypeBase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IFadeBackgroundFadeInEffectBlack>(options);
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
				return rootElement.Deserialize<IFadeBackgroundFadeInEffectScreenEffect>(options);
			}
			return rootElement.Deserialize<IFadeBackgroundFadeInEffectBlack>(options);
		}
		return rootElement.Deserialize<IFadeBackgroundFadeInEffectBlack>(options);
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeInEffectTypeBase value, JsonSerializerOptions options)
	{
		if (!(value is IFadeBackgroundFadeInEffectBlack value2))
		{
			if (!(value is IFadeBackgroundFadeInEffectScreenEffect value3))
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
