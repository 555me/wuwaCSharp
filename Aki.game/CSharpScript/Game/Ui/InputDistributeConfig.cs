using System;
using Aki.Config;

namespace CSharpScript.Game.Ui;

[Config(0)]
public class InputDistributeConfig : ConfigBase
{
	private static InputDistributeConfig? _Instance;

	public static InputDistributeConfig Instance => _Instance;

	public bool IsViewAllowFightInput(EUiViewName viewName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigUiShowByViewName.GetConfig((string)viewName, true);
		if (!config.HasValue)
		{
			return false;
		}
		UiShow value = config.Value;
		return value.IsAllowFightInput;
	}

	public static InputDistributeConfig GetOrCreateInstance()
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
		_Instance = new InputDistributeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputDistributeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
