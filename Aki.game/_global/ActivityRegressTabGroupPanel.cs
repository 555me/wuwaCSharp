using System;
using System.Collections.Generic;
using UnrealEngine;

public class ActivityRegressTabGroupPanel
{
	private TabComponent<ActivityRegressTabSwitchItemPanel>? TabGroup;

	private List<ActivityRegressTabSwitchItemCommonData>? TabCommonDataList;

	public UUIHorizontalLayout TabLayout;

	public UUIItem TabItem;

	public readonly Action<int>? TabCallBack;

	public ActivityRegressTabGroupPanel(UUIHorizontalLayout tabLayout, UUIItem tabItem, Action<int> tabCallBack)
	{
		TabLayout = tabLayout;
		TabItem = tabItem;
		TabCallBack = tabCallBack;
	}

	public void Init()
	{
		TabGroup = new TabComponent<ActivityRegressTabSwitchItemPanel>(((ULGUIBehaviour)TabLayout).GetRootComponent(), TabItemProxyCreate, ToggleCallBack, TabItem);
	}

	private ActivityRegressTabSwitchItemPanel TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new ActivityRegressTabSwitchItemPanel();
	}

	private void ToggleCallBack(int gridIndex)
	{
		TabCallBack?.Invoke(gridIndex);
	}

	public void RefreshByData(List<ActivityRegressTabSwitchItemCommonData> tabCommonDataList, int subTabIndex)
	{
		TabCommonDataList = tabCommonDataList;
		if (tabCommonDataList.Count > 0)
		{
			UpdateTabs(subTabIndex);
		}
	}

	private void UpdateTabs(int subTabIndex)
	{
		int count = TabCommonDataList.Count;
		int tabIndex = subTabIndex;
		TabGroup.RefreshTabItemByLength(count, () =>
		{
			foreach (KeyValuePair<int, ActivityRegressTabSwitchItemPanel> item in TabGroup.GetTabItemMap())
			{
				int key = item.Key;
				ActivityRegressTabSwitchItemPanel value = item.Value;
				ActivityRegressTabSwitchItemCommonData tabData = TabCommonDataList[key];
				value.UpdateView(tabData);
			}
			TabGroup.SelectToggleByIndex(tabIndex);
		});
	}

	public void Destroy()
	{
		TabGroup.Destroy();
	}
}
