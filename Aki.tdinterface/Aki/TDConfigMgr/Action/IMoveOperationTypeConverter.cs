using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IMoveOperationTypeConverter : JsonConverter<IMoveOperationType>
{
	public override IMoveOperationType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IEnableMoveOperation>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		string text = value.GetString();
		if (!(text == "Enable"))
		{
			if (text == "Disable")
			{
				return rootElement.Deserialize<IDisableMoveOperation>(options);
			}
			return rootElement.Deserialize<IEnableMoveOperation>(options);
		}
		return rootElement.Deserialize<IEnableMoveOperation>(options);
	}

	public override void Write(Utf8JsonWriter writer, IMoveOperationType value, JsonSerializerOptions options)
	{
		if (!(value is IEnableMoveOperation value2))
		{
			if (!(value is IDisableMoveOperation value3))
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
