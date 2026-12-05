using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESkillTypeJsonConverter : JsonConverter<ESkillType>
{
	public override ESkillType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESkillType.NormalSkill;
		}
		return ESkillTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESkillType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
