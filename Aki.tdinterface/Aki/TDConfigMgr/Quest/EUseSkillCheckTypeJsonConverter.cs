using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EUseSkillCheckTypeJsonConverter : JsonConverter<EUseSkillCheckType>
{
	public override EUseSkillCheckType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUseSkillCheckType.CheckSkillGenre;
		}
		return EUseSkillCheckTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUseSkillCheckType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
