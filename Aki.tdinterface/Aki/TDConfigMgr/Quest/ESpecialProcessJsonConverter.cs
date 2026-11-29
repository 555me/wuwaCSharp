using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESpecialProcessJsonConverter : JsonConverter<ESpecialProcess>
{
	public override ESpecialProcess Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialProcess.LowMemorySceneSwitch;
		}
		return ESpecialProcessExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialProcess value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
