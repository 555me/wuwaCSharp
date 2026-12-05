using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESwitchDataLayersTransitionTypeJsonConverter : JsonConverter<ESwitchDataLayersTransitionType>
{
	public override ESwitchDataLayersTransitionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESwitchDataLayersTransitionType.Sequence;
		}
		return ESwitchDataLayersTransitionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESwitchDataLayersTransitionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
