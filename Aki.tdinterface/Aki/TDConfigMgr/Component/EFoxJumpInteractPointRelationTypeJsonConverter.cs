using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFoxJumpInteractPointRelationTypeJsonConverter : JsonConverter<EFoxJumpInteractPointRelationType>
{
	public override EFoxJumpInteractPointRelationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFoxJumpInteractPointRelationType.ThisEntity;
		}
		return EFoxJumpInteractPointRelationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFoxJumpInteractPointRelationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
