using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class TConfigVersionKeyJsonConverter : JsonConverter<TConfigVersionKey>
{
	public override TConfigVersionKey Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return TConfigVersionKey.FsmVersion;
		}
		return TConfigVersionKeyExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, TConfigVersionKey value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
