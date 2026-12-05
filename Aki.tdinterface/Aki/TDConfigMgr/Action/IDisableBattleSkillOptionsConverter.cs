using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableBattleSkillOptionsConverter : JsonConverter<IDisableBattleSkillOptions>
{
	public override IDisableBattleSkillOptions? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableBattleSkillOptions.CreateFromSetValue(JsonSerializer.Deserialize<IDisableBattleSkillOptions_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableBattleSkillOptions value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
