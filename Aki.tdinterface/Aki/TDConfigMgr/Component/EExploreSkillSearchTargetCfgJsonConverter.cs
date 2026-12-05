using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EExploreSkillSearchTargetCfgJsonConverter : JsonConverter<EExploreSkillSearchTargetCfg>
{
	public override EExploreSkillSearchTargetCfg Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExploreSkillSearchTargetCfg.AngleWeight;
		}
		return EExploreSkillSearchTargetCfgExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExploreSkillSearchTargetCfg value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
