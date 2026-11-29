using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IResetPosTypeConverter : JsonConverter<IResetPosType>
{
	public override IResetPosType? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (!rootElement.TryGetProperty("Type", out var value))
		{
			return rootElement.Deserialize<IResetPosByPosEntity>(options);
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			return null;
		}
		string text = value.GetString();
		if (!(text == "PosEntity"))
		{
			if (text == "ResetPoint")
			{
				return rootElement.Deserialize<IResetPosByResetPoint>(options);
			}
			return rootElement.Deserialize<IResetPosByPosEntity>(options);
		}
		return rootElement.Deserialize<IResetPosByPosEntity>(options);
	}

	public override void Write(Utf8JsonWriter writer, IResetPosType value, JsonSerializerOptions options)
	{
		if (!(value is IResetPosByPosEntity value2))
		{
			if (!(value is IResetPosByResetPoint value3))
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
