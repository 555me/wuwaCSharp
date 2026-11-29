using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public class PlatformSdkServerMsgJsonConverter : JsonConverter<PlatformSdkServerMsg>
{
	public override PlatformSdkServerMsg Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return PlatformSdkServerMsg.BadHttp;
		}
		return PlatformSdkServerMsgExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, PlatformSdkServerMsg value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
