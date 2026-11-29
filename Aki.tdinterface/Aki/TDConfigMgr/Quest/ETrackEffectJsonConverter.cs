using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETrackEffectJsonConverter : JsonConverter<ETrackEffect>
{
	public override ETrackEffect Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrackEffect.LongLightBeam;
		}
		return ETrackEffectExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrackEffect value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
