using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESceneTextGuideUiScaleTypeJsonConverter : JsonConverter<ESceneTextGuideUiScaleType>
{
	public override ESceneTextGuideUiScaleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneTextGuideUiScaleType.FarBigNearSmall;
		}
		return ESceneTextGuideUiScaleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneTextGuideUiScaleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
