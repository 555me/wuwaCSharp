using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Launcher.Util.Json;

namespace CSharpScript.Launcher.Util;

public class JsonSettings : IStaticVariableResetter
{
	public static JsonSerializerOptions? EncodeOptions;

	public static JsonSerializerOptions? DecodeOptions;

	static JsonSettings()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		JsonSerializerOptions options = LauncherJsonSettings.CreateOptions(JsonIgnoreCondition.WhenWritingNull);
		EncodeOptions = LauncherJsonSettings.CreateOptionsWithMarkerConverters(options);
		DecodeOptions = LauncherJsonSettings.CreateOptionsWithMarkerConverters(options);
	}

	public static void ResetStaticDefaultValue()
	{
		EncodeOptions = null;
		DecodeOptions = null;
	}
}
