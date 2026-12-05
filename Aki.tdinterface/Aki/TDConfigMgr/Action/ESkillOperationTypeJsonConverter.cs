using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESkillOperationTypeJsonConverter : JsonConverter<ESkillOperationType>
{
	public override ESkillOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESkillOperationType.Enable;
		}
		return ESkillOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESkillOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
