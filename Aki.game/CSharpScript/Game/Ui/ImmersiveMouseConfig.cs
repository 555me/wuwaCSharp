using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Ui;

[Config(0)]
public class ImmersiveMouseConfig : ConfigBase
{
	private static ImmersiveMouseConfig? _Instance;

	public static ImmersiveMouseConfig Instance => _Instance;

	public IReadOnlyList<ImmersiveMouse> GetAllImmersiveMouseViewConfig()
	{
		return ConfigImmersiveMouseAll.GetConfigList(true);
	}

	public ImmersiveMouse GetImmersiveMouseViewConfigByViewName(EUiViewName viewName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ConfigImmersiveMouseByViewName.GetConfig((string)viewName, true).Value;
	}

	public static ImmersiveMouseConfig GetOrCreateInstance()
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
		_Instance = new ImmersiveMouseConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ImmersiveMouseConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
