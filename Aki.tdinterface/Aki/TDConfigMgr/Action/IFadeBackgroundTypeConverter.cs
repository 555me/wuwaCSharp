using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundTypeConverter : JsonConverter<IFadeBackgroundType>
{
	public override IFadeBackgroundType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IFadeBackgroundSpine>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString() switch
		{
			"Spine" => (IFadeBackgroundType?)rootElement.Deserialize<IFadeBackgroundSpine>(options), 
			"BackgroundImage" => rootElement.Deserialize<IFadeBackgroundImage>(options), 
			"UiPrefab" => rootElement.Deserialize<IFadeBackgroundUiPrefab>(options), 
			_ => rootElement.Deserialize<IFadeBackgroundSpine>(options), 
		};
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundType value, JsonSerializerOptions options)
	{
		if (!(value is IFadeBackgroundSpine value2))
		{
			if (!(value is IFadeBackgroundImage value3))
			{
				if (!(value is IFadeBackgroundUiPrefab value4))
				{
					throw new JsonException($"还未支持的变量类型:{value.GetType()}");
				}
				JsonSerializer.Serialize(writer, value4, options);
			}
			else
			{
				JsonSerializer.Serialize(writer, value3, options);
			}
		}
		else
		{
			JsonSerializer.Serialize(writer, value2, options);
		}
	}
}
