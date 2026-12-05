using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class TPublicConfigKeyJsonConverter : JsonConverter<TPublicConfigKey>
{
	public override TPublicConfigKey Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return TPublicConfigKey.AppTag;
		}
		return TPublicConfigKeyExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, TPublicConfigKey value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
