using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELevelPrefabBpTypeJsonConverter : JsonConverter<ELevelPrefabBpType>
{
	public override ELevelPrefabBpType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELevelPrefabBpType.Item;
		}
		return ELevelPrefabBpTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELevelPrefabBpType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
