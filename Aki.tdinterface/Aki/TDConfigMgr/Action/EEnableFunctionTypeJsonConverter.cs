using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEnableFunctionTypeJsonConverter : JsonConverter<EEnableFunctionType>
{
	public override EEnableFunctionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEnableFunctionType.TeleportDungeon;
		}
		return EEnableFunctionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEnableFunctionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
