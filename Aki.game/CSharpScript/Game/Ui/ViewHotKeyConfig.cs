using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Ui;

[Config(0)]
public class ViewHotKeyConfig : ConfigBase
{
	private static ViewHotKeyConfig? _Instance;

	public static ViewHotKeyConfig Instance => _Instance;

	public IReadOnlyList<OpenAndCloseViewHotKey>? GetAllOpenAndCloseViewHotKeyConfig()
	{
		return ConfigOpenAndCloseViewHotKeyAll.GetConfigList(true);
	}

	public IReadOnlyList<OpenAndCloseViewHotKey>? GetOpenAndCloseViewHotKeyConfigListByActionName(string actionName)
	{
		return ConfigOpenAndCloseViewHotKeyByActionName.GetConfigList(actionName, true);
	}

	public static ViewHotKeyConfig GetOrCreateInstance()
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
		_Instance = new ViewHotKeyConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ViewHotKeyConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
