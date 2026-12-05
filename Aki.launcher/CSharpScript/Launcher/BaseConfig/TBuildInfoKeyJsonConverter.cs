using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class TBuildInfoKeyJsonConverter : JsonConverter<TBuildInfoKey>
{
	public override TBuildInfoKey Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return TBuildInfoKey.BuildId;
		}
		return TBuildInfoKeyExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, TBuildInfoKey value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
