using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class DynamicTabConfig : ConfigBase
{
	private static DynamicTabConfig? _Instance;

	public static DynamicTabConfig Instance => _Instance;

	public List<UiDynamicTab> GetViewTabList(string parentViewName)
	{
		List<UiDynamicTab> list = ConfigCommon.ToList<UiDynamicTab>(ConfigUiDynamicTabByParentViewName.GetConfigList(parentViewName, true));
		list?.Sort(SortByTabIndex);
		return list ?? new List<UiDynamicTab>();
	}

	public List<EUiTabViewName> GetTabViewNameList(string parentViewName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = GetViewTabList(parentViewName);
		List<EUiTabViewName> list = new List<EUiTabViewName>();
		foreach (UiDynamicTab item in viewTabList)
		{
			UiDynamicTab current = item;
			list.Add((EUiTabViewName)current.ChildViewName);
		}
		return list;
	}

	public UiDynamicTab GetViewTab(string childViewName)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigUiDynamicTabByChildViewName.GetConfig(childViewName, true).GetValueOrDefault();
	}

	private int SortByTabIndex(UiDynamicTab a, UiDynamicTab b)
	{
		return a.TabIndex.CompareTo(b.TabIndex);
	}

	public UiDynamicTab GetTabViewConfById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigUiDynamicTabById.GetConfig(id, true).GetValueOrDefault();
	}

	public static DynamicTabConfig GetOrCreateInstance()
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
		_Instance = new DynamicTabConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DynamicTabConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
