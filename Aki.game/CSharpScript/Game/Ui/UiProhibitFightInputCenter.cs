using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class UiProhibitFightInputCenter : Singleton
{
	private readonly Dictionary<string, IUiProhibitRefreshData> ExtraUiProhibitRefreshDataMap = new Dictionary<string, IUiProhibitRefreshData>();

	private static UiProhibitFightInputCenter? _instance;

	public static UiProhibitFightInputCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiProhibitFightInputCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void RegisterExtraRefreshData(string tag, IUiProhibitRefreshData data)
	{
		ExtraUiProhibitRefreshDataMap[tag] = data;
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "注册禁止战斗输入额外的输入刷新数据", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
	}

	public void UnRegisterExtraRefreshData(string tag)
	{
		ExtraUiProhibitRefreshDataMap.Remove(tag);
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "注销禁止战斗输入额外的输入刷新数据", new ReadOnlySpan<(string, object)>(("Tag", (object)tag)));
	}

	public string CheckExtraRefreshData()
	{
		foreach (KeyValuePair<string, IUiProhibitRefreshData> item in ExtraUiProhibitRefreshDataMap)
		{
			string key = item.Key;
			if (item.Value.CheckCondition())
			{
				return key;
			}
		}
		return "";
	}

	public IUiProhibitRefreshData? GetExtraRefreshData(string tag)
	{
		if (ExtraUiProhibitRefreshDataMap.TryGetValue(tag, out IUiProhibitRefreshData value))
		{
			return value;
		}
		return null;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiProhibitFightInputCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiProhibitFightInputCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
