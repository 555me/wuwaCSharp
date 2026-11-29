using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ISkillOperationTypeConverter : JsonConverter<ISkillOperationType>
{
	public override ISkillOperationType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IEnableSkillOperation>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		return value.GetString() switch
		{
			"Enable" => (ISkillOperationType?)rootElement.Deserialize<IEnableSkillOperation>(options), 
			"Disable" => rootElement.Deserialize<IDisableSkillOperation>(options), 
			"DisableSection" => rootElement.Deserialize<IDisableSectionalSkillOperation>(options), 
			_ => rootElement.Deserialize<IEnableSkillOperation>(options), 
		};
	}

	public override void Write(Utf8JsonWriter writer, ISkillOperationType value, JsonSerializerOptions options)
	{
		if (!(value is IEnableSkillOperation value2))
		{
			if (!(value is IDisableSkillOperation value3))
			{
				if (!(value is IDisableSectionalSkillOperation value4))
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
