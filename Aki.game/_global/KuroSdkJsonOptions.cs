using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpScript.Core.Common;

public class KuroSdkJsonOptions : IStaticVariableResetter
{
	private static JsonSerializerOptions? _unescaped;

	public static JsonSerializerOptions Unescaped => _unescaped;

	static KuroSdkJsonOptions()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_unescaped = new JsonSerializerOptions(JsonSettings.EncodeOptions)
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_unescaped = null;
	}
}
