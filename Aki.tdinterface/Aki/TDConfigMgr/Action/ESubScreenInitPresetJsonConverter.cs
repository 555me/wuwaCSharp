using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESubScreenInitPresetJsonConverter : JsonConverter<ESubScreenInitPreset>
{
	public override ESubScreenInitPreset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESubScreenInitPreset.Left;
		}
		return ESubScreenInitPresetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESubScreenInitPreset value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
