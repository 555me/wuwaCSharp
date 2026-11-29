using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInteractPlayerDiractionTypeJsonConverter : JsonConverter<EInteractPlayerDiractionType>
{
	public override EInteractPlayerDiractionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractPlayerDiractionType.Npc;
		}
		return EInteractPlayerDiractionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractPlayerDiractionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
