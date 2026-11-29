using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableExploreSkillConverter : JsonConverter<IDisableExploreSkill>
{
	public override IDisableExploreSkill? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableExploreSkill.CreateFromSetValue(JsonSerializer.Deserialize<IDisableExploreSkill_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableExploreSkill value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
