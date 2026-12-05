using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveInteractDanmakuTriggerTypeJsonConverter : JsonConverter<ELiveInteractDanmakuTriggerType>
{
	public override ELiveInteractDanmakuTriggerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveInteractDanmakuTriggerType.SkillGenre;
		}
		return ELiveInteractDanmakuTriggerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveInteractDanmakuTriggerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
