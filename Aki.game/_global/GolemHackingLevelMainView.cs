using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GolemHackingLevelMainView(UiViewInfo info) : UiTickViewBase(info)
{
	private enum EDefine
	{
		CaptionItem,
		PanelProgress,
		TxtProgress,
		SvList,
		Item
	}

	protected PopupCaptionItem CaptionItem;

	protected GenericScrollViewNew<GolemHackingLevelGroupTab, GolemHackingLevelGroupInfo> LevelLayout;

	protected GolemHackingActivityData ActivityData;

	protected int CurSelected = -1;

	protected bool HasFirstInit;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedClose);
		CaptionItem.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(576);
		});
		LevelLayout = new GenericScrollViewNew<GolemHackingLevelGroupTab, GolemHackingLevelGroupInfo>(GetScrollViewWithScrollbar(3), CreateLevel);
		ActivityData = GolemHackingController.Instance.GetActivityData();
		RefreshCurSelected();
	}

	protected void RefreshCurSelected()
	{
		List<GolemHackingLevelGroupInfo> levelGroupList = ActivityData.GetLevelGroupList();
		for (int num = levelGroupList.Count - 1; num >= 0; num--)
		{
			GolemHackingLevelGroupInfo golemHackingLevelGroupInfo = levelGroupList[num];
			if (ActivityData.GetGroupState(golemHackingLevelGroupInfo.Group).Item1 == EGolemHackingGroupState.Normal)
			{
				CurSelected = num;
				break;
			}
		}
		if (CurSelected == -1)
		{
			CurSelected = levelGroupList.Count - 1;
		}
	}

	protected override void OnBeforeShow()
	{
		var (num, num2) = ActivityData.GetGroupProgressState();
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "IntrusionProtocolActivity_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
		int count = LevelLayout.GetScrollItemList().Count;
		List<GolemHackingLevelGroupInfo> levelGroupList = ActivityData.GetLevelGroupList();
		if (count != levelGroupList.Count && count > 0)
		{
			CurSelected = levelGroupList.Count - 1;
			HasFirstInit = false;
		}
		LevelLayout.RefreshByData(levelGroupList, () =>
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected Obj, but got Unknown
			bool cacheRewardFocus = GolemHackingController.Instance.CacheRewardFocus;
			if (!HasFirstInit || cacheRewardFocus)
			{
				if (cacheRewardFocus)
				{
					RefreshCurSelected();
					GolemHackingController.Instance.CacheRewardFocus = false;
				}
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					OnLateUpdate();
				}), (Stat)null, (string)null);
			}
		}, playGridAnim: true);
	}

	protected override void OnTick(float delta)
	{
		foreach (GolemHackingLevelGroupTab scrollItem in LevelLayout.GetScrollItemList())
		{
			scrollItem.OnTick();
		}
	}

	protected void OnLateUpdate()
	{
		((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			HasFirstInit = true;
			TimerSystem.Instance.Next((TTimerAction)((float num) =>
			{
				List<GolemHackingLevelGroupInfo> levelGroupList = ActivityData.GetLevelGroupList();
				int index = ((CurSelected + 2 < levelGroupList.Count) ? (CurSelected + 2) : (levelGroupList.Count - 1));
				UUIItem itemByIndex = LevelLayout.GetItemByIndex(index);
				if (itemByIndex != null)
				{
					LevelLayout.ScrollTo(itemByIndex, bTweenAnim: true);
					if (Info.Instance.IsInGamepad())
					{
						UUIItem itemByIndex2 = LevelLayout.GetItemByIndex(CurSelected);
						UiNavigationNewController.Instance.SetNavigationFocusForViewByRootItem(itemByIndex2, "Group1", checkDirty: true);
					}
				}
			}), (Stat)null, (string)null);
			((FScriptDelegate)((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).OnLateUpdate).Unbind();
		}));
	}

	private void OnClickedClose()
	{
		CloseMe();
	}

	private void OnClickedCallback(GolemHackingLevelGroupInfo data, int gridIndex)
	{
		if (ActivityData.GetGroupState(data.Group).Item1 == EGolemHackingGroupState.Locked)
		{
			ActivityData.GetGroupLockTips(data.Group);
			return;
		}
		CurSelected = gridIndex;
		UiManager.Instance.OpenView(EUiViewName.GolemHackingLevelDetailView, data);
	}

	private GolemHackingLevelGroupTab CreateLevel()
	{
		return new GolemHackingLevelGroupTab
		{
			OnClickedCallback = OnClickedCallback
		};
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		GolemHackingController.Instance.CloseActivityView(closeActivities);
	}
}
