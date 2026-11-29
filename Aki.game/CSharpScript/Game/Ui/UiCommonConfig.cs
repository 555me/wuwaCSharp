using System;
using Aki.Config;

namespace CSharpScript.Game.Ui;

[Config(0)]
public class UiCommonConfig : ConfigBase
{
	private static UiCommonConfig? _Instance;

	public static UiCommonConfig Instance => _Instance;

	public Nullable GetNpcSystemBackgroundByViewName(string viewName)
	{
		return ConfigNpcSystemBackgroundByViewName.GetConfig(viewName, true);
	}

	public Nullable GetInteractBackgroundByViewName(string viewName)
	{
		return ConfigInteractBackGroundByViewName.GetConfig(viewName, true);
	}

	public static UiCommonConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new UiCommonConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiCommonConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
