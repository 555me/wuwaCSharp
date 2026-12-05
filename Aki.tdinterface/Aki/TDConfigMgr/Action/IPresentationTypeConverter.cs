using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IPresentationTypeConverter : JsonConverter<IPresentationType>
{
	public override IPresentationType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IResetPresentationFailure>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		_ = value.GetString() == "Failure";
		return rootElement.Deserialize<IResetPresentationFailure>(options);
	}

	public override void Write(Utf8JsonWriter writer, IPresentationType value, JsonSerializerOptions options)
	{
		if (value is IResetPresentationFailure value2)
		{
			JsonSerializer.Serialize(writer, value2, options);
			return;
		}
		throw new JsonException($"还未支持的变量类型:{value.GetType()}");
	}
}
