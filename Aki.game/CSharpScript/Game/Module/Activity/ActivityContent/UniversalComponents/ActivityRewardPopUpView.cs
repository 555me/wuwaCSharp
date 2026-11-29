using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public class ActivityRewardPopUpView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	protected IActivityRewardViewData? Data;

	protected List<IActivityRewardData> DataList = new List<IActivityRewardData>();

	protected GenericLayout<ActivityRewardPopUpContent, IActivityRewardData>? ContentLayout;

	protected GenericLayout<TabItem, IActivityTab>? TabLayout;

	private int SelectOnTabIndex;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, RefreshByData);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRewardPopUpView, (Delegate)new Action<IActivityRewardViewData>(RefreshByData));
	}

	protected override void OnStart()
	{
		Data = OpenParam as IActivityRewardViewData;
		if (Data != null)
		{
			ContentLayout = new GenericLayout<ActivityRewardPopUpContent, IActivityRewardData>((UUILayoutBase)(object)GetVerticalLayout(1), InitContentItem);
			TabLayout = new GenericLayout<TabItem, IActivityTab>((UUILayoutBase)(object)GetHorizontalLayout(4), InitTabItem);
			((UUIItem)GetText(6)).SetUIActive(false);
			Refresh();
		}
	}

	protected ActivityRewardPopUpContent InitContentItem()
	{
		return new ActivityRewardPopUpContent
		{
			CloseViewFunction = () =>
			{
				CloseMe();
			}
		};
	}

	protected TabItem InitTabItem()
	{
		return new TabItem();
	}

	protected void Refresh()
	{
		RefreshTab();
		RefreshTitle();
	}

	private void RefreshByData(IActivityRewardViewData data)
	{
		if (Data == null || !(data.Source != Data.Source))
		{
			Data = data;
			Refresh();
		}
	}

	private void RefreshTab()
	{
		if (Data.DataPageList.Count == 0)
		{
			return;
		}
		List<IActivityTab> list = new List<IActivityTab>();
		bool flag = false;
		foreach (IActivityRewardDataPage dataPage in Data.DataPageList)
		{
			if (!flag && dataPage.TabName != null && !StringUtils.IsEmpty(dataPage.TabName))
			{
				flag = true;
			}
			ActivityTab item = new ActivityTab
			{
				TabData = dataPage,
				TabFunction = TabFunction,
				TabCanExecuteFunction = TabCanExecuteFunction
			};
			list.Add(item);
		}
		TabLayout?.RefreshByData(list, () =>
		{
			TabLayout.GetLayoutItemByIndex(SelectOnTabIndex)?.SetTabToggleState(state: true, true);
		});
		GetItem(3).SetUIActive(flag);
	}

	private void RefreshList(List<IActivityRewardData> dataList)
	{
		DataList = dataList;
		ContentLayout?.RefreshByData(DataList);
	}

	private void RefreshTips(bool show, string? text = null)
	{
		if (!string.IsNullOrEmpty(text))
		{
			GetText(6).SetText(text, true);
		}
		((UUIItem)GetText(6)).SetUIActive(show);
	}

	private void RefreshTitle()
	{
		if (!string.IsNullOrEmpty(Data.TitleTextId))
		{
			GetText(0).ShowTextNew(Data.TitleTextId);
		}
		else
		{
			GetText(0).ShowTextNew("PrefabTextItem_2743475244_Text");
		}
	}

	private void TabFunction(int tabId)
	{
		IActivityRewardDataPage activityRewardDataPage = Data.DataPageList[tabId];
		int selectOnTabIndex = SelectOnTabIndex;
		SelectOnTabIndex = tabId;
		if (selectOnTabIndex >= 0 && selectOnTabIndex != SelectOnTabIndex)
		{
			TabLayout.GetLayoutItemByIndex(selectOnTabIndex)?.SetTabToggleState(state: false, false);
		}
		RefreshList(activityRewardDataPage.DataList);
		RefreshTips(activityRewardDataPage.TabTips != null, activityRewardDataPage.TabTips);
	}

	private bool TabCanExecuteFunction(bool isSelected, int tabId)
	{
		return true;
	}
}
