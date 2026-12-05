using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class SetPlayerOperationRestrictionConverter : JsonConverter<SetPlayerOperationRestriction>
{
	public override SetPlayerOperationRestriction? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IEnableAllPlayerOperation>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString() switch
		{
			"EnableAll" => (SetPlayerOperationRestriction?)rootElement.Deserialize<IEnableAllPlayerOperation>(options), 
			"DisableAll" => rootElement.Deserialize<IDisableAllPlayerOperation>(options), 
			"DisableModule" => rootElement.Deserialize<IDisableModulePlayerOperation>(options), 
			_ => rootElement.Deserialize<IEnableAllPlayerOperation>(options), 
		};
	}

	public override void Write(Utf8JsonWriter writer, SetPlayerOperationRestriction value, JsonSerializerOptions options)
	{
		if (!(value is IEnableAllPlayerOperation value2))
		{
			if (!(value is IDisableAllPlayerOperation value3))
			{
				if (!(value is IDisableModulePlayerOperation value4))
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
