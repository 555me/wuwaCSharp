using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientSetSeasonStateTypeJsonConverter : JsonConverter<EClientSetSeasonStateType>
{
	public override EClientSetSeasonStateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientSetSeasonStateType.SwitchSeason;
		}
		return EClientSetSeasonStateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientSetSeasonStateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
