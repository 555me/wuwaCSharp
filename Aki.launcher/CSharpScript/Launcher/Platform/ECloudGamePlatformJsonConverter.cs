using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Platform;

public class ECloudGamePlatformJsonConverter : JsonConverter<ECloudGamePlatform>
{
	public override ECloudGamePlatform Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECloudGamePlatform.Android;
		}
		return ECloudGamePlatformExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECloudGamePlatform value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
