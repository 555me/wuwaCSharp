using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IUiOperationTypeConverter : JsonConverter<IUiOperationType>
{
	public override IUiOperationType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IEnableUiOperation>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString() switch
		{
			"Enable" => (IUiOperationType?)rootElement.Deserialize<IEnableUiOperation>(options), 
			"Disable" => rootElement.Deserialize<IDisableUiOperation>(options), 
			"EnableSectionalUi" => rootElement.Deserialize<IEnableSectionalUi>(options), 
			_ => rootElement.Deserialize<IEnableUiOperation>(options), 
		};
	}

	public override void Write(Utf8JsonWriter writer, IUiOperationType value, JsonSerializerOptions options)
	{
		if (!(value is IEnableUiOperation value2))
		{
			if (!(value is IDisableUiOperation value3))
			{
				if (!(value is IEnableSectionalUi value4))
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
