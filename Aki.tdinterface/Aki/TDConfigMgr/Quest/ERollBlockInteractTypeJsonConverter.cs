using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERollBlockInteractTypeJsonConverter : JsonConverter<ERollBlockInteractType>
{
	public override ERollBlockInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERollBlockInteractType.Normal;
		}
		return ERollBlockInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERollBlockInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
