using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETakePhoto2ModeJsonConverter : JsonConverter<ETakePhoto2Mode>
{
	public override ETakePhoto2Mode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETakePhoto2Mode.BeforeYourEyes;
		}
		return ETakePhoto2ModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETakePhoto2Mode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
