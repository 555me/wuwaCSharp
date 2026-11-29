using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class EDropCatchRoleSkillStateJsonConverter : JsonConverter<EDropCatchRoleSkillState>
{
	public override EDropCatchRoleSkillState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDropCatchRoleSkillState.Disable;
		}
		return EDropCatchRoleSkillStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDropCatchRoleSkillState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
