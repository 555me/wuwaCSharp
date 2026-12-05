using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ICameraOperationTypeConverter : JsonConverter<ICameraOperationType>
{
	public override ICameraOperationType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IEnableCameraOperation>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString() switch
		{
			"Enable" => (ICameraOperationType?)rootElement.Deserialize<IEnableCameraOperation>(options), 
			"EnableSection" => rootElement.Deserialize<IEnableSectionalCameraOperation>(options), 
			"Disable" => rootElement.Deserialize<IDisableCameraOperation>(options), 
			_ => rootElement.Deserialize<IEnableCameraOperation>(options), 
		};
	}

	public override void Write(Utf8JsonWriter writer, ICameraOperationType value, JsonSerializerOptions options)
	{
		if (!(value is IEnableCameraOperation value2))
		{
			if (!(value is IEnableSectionalCameraOperation value3))
			{
				if (!(value is IDisableCameraOperation value4))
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
