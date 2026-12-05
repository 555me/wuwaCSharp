using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETeamDisplayModeInSkillOpJsonConverter : JsonConverter<ETeamDisplayModeInSkillOp>
{
	public override ETeamDisplayModeInSkillOp Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETeamDisplayModeInSkillOp.Normal;
		}
		return ETeamDisplayModeInSkillOpExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETeamDisplayModeInSkillOp value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
