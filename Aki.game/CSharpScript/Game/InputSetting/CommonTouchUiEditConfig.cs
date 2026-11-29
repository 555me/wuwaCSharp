using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public class CommonTouchUiEditConfig : ConfigBase
{
	private static CommonTouchUiEditConfig? _Instance;

	public static CommonTouchUiEditConfig Instance => _Instance;

	public IReadOnlyList<CommonTouchUiEdit>? GetConfigListByEditGroup(int group)
	{
		return ConfigCommonTouchUiEditByEditGroup.GetConfigList(group, true);
	}

	public Nullable GetConfigById(int id)
	{
		return ConfigCommonTouchUiEditById.GetConfig(id, true);
	}

	public IReadOnlyList<CommonTouchUiEdit>? GetConfigListByPanelResId(string resId)
	{
		return ConfigCommonTouchUiEditByPanelResId.GetConfigList(resId, true);
	}

	public Nullable GetGroupConfigById(int id)
	{
		return ConfigCommonTouchUiEditGroupById.GetConfig(id, true);
	}

	public static CommonTouchUiEditConfig GetOrCreateInstance()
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
		_Instance = new CommonTouchUiEditConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonTouchUiEditConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
