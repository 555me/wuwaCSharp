using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EQuickHackAutoCloseTypeJsonConverter : JsonConverter<EQuickHackAutoCloseType>
{
	public override EQuickHackAutoCloseType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQuickHackAutoCloseType.OnSkillSelected;
		}
		return EQuickHackAutoCloseTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQuickHackAutoCloseType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
