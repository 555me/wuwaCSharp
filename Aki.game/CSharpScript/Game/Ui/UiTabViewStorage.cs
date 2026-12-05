using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class UiTabViewStorage : Singleton
{
	private readonly Dictionary<EUiTabViewName, IUiTabViewTsInfo> UiTabViewStorageMap = new Dictionary<EUiTabViewName, IUiTabViewTsInfo>();

	private static UiTabViewStorage? _instance;

	public static UiTabViewStorage Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiTabViewStorage();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public IUiTabViewTsInfo GetUiTabViewBase(EUiTabViewName tabViewName)
	{
		UiTabViewStorageMap.TryGetValue(tabViewName, out IUiTabViewTsInfo value);
		return value;
	}

	public void AddUiTabViewBase((EUiTabViewName, Type, string)[] uiTabViewTsInfoList)
	{
		for (int i = 0; i < uiTabViewTsInfoList.Length; i++)
		{
			(EUiTabViewName, Type, string) uiTabViewTsInfo = uiTabViewTsInfoList[i];
			UiTabViewStorageMap[uiTabViewTsInfo.Item1] = new UiTabViewTsInfo(() => (UiTabViewBase)Activator.CreateInstance(uiTabViewTsInfo.Item2), uiTabViewTsInfo.Item3);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiTabViewStorage? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiTabViewStorage()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
