using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EEffectSplineCreateModeJsonConverter : JsonConverter<EEffectSplineCreateMode>
{
	public override EEffectSplineCreateMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEffectSplineCreateMode.WholeLine;
		}
		return EEffectSplineCreateModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEffectSplineCreateMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
