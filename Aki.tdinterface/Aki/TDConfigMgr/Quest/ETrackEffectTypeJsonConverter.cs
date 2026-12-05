using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETrackEffectTypeJsonConverter : JsonConverter<ETrackEffectType>
{
	public override ETrackEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrackEffectType.AutoChange;
		}
		return ETrackEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrackEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
