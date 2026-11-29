using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInteractEntityPartBindTypeJsonConverter : JsonConverter<EInteractEntityPartBindType>
{
	public override EInteractEntityPartBindType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractEntityPartBindType.Prefab;
		}
		return EInteractEntityPartBindTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractEntityPartBindType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
