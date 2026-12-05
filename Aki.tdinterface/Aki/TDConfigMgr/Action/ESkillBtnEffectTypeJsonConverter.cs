using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESkillBtnEffectTypeJsonConverter : JsonConverter<ESkillBtnEffectType>
{
	public override ESkillBtnEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESkillBtnEffectType.MusicBattleBtnEffect;
		}
		return ESkillBtnEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESkillBtnEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
