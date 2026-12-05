using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAvgShakeUiIntensityJsonConverter : JsonConverter<EAvgShakeUiIntensity>
{
	public override EAvgShakeUiIntensity Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAvgShakeUiIntensity.Weak;
		}
		return EAvgShakeUiIntensityExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAvgShakeUiIntensity value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
