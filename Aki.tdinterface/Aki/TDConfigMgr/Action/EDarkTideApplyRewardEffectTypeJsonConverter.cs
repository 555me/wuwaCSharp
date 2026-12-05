using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDarkTideApplyRewardEffectTypeJsonConverter : JsonConverter<EDarkTideApplyRewardEffectType>
{
	public override EDarkTideApplyRewardEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDarkTideApplyRewardEffectType.RefreshDyingCount;
		}
		return EDarkTideApplyRewardEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDarkTideApplyRewardEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
