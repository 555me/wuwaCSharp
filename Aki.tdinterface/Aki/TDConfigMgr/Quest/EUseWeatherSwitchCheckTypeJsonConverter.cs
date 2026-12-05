using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EUseWeatherSwitchCheckTypeJsonConverter : JsonConverter<EUseWeatherSwitchCheckType>
{
	public override EUseWeatherSwitchCheckType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUseWeatherSwitchCheckType.SpecifiedWeather;
		}
		return EUseWeatherSwitchCheckTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUseWeatherSwitchCheckType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
