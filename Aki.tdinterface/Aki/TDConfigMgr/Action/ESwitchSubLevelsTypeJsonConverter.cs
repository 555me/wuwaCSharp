using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESwitchSubLevelsTypeJsonConverter : JsonConverter<ESwitchSubLevelsType>
{
	public override ESwitchSubLevelsType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESwitchSubLevelsType.Directly;
		}
		return ESwitchSubLevelsTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESwitchSubLevelsType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
