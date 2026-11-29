using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERandomPrefabTypeJsonConverter : JsonConverter<ERandomPrefabType>
{
	public override ERandomPrefabType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERandomPrefabType.Rogue;
		}
		return ERandomPrefabTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERandomPrefabType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
