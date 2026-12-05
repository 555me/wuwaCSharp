using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;

public class RegionalTerminalBarItem : UiPanelBase, IWorldMapItemVisibleControlInterface
{
	public static class EComponents
	{
		public const int ScrollView = 0;

		public const int GameplayItem = 1;

		public const int BtnFold = 2;

		public const int ItemLockBtnFold = 3;

		public const int RedDotBtnFold = 4;

		public const int BtnMenu = 5;

		public const int RedDotBtnMenu = 6;

		public const int BtnUnfold = 7;

		public const int ItemLockBtnUnfold = 8;

		public const int RedDotBtnUnfold = 9;
	}

	public static class ESequenceName
	{
		public const string Start = "Start";

		public const string Close = "Close";
	}

	private LevelSequencePlayer LevelSequencePlayer;

	private GenericScrollViewNew<RegionalTerminalBarGameplayItem, RegionalTerminalGameplayData> LayoutGameplay;

	private bool HasTerminalRedDot;

	private bool HasShowGameplayRedDot;

	private bool FoldState;

	private bool CanUnfold;

	private bool AnimState;

	private bool IsGameplayListShow;

	private List<RegionalTerminalGameplayData> CurrentDataList = new List<RegionalTerminalGameplayData>();

	public EWorldMapShowMode ShowMode { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickButtonFold));
		num++;
		span2[num] = (7, new Action(OnClickButtonUnfold));
		num++;
		span2[num] = (5, new Action(OnClickButtonMenu));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceFinishEvent);
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		LayoutGameplay = new GenericScrollViewNew<RegionalTerminalBarGameplayItem, RegionalTerminalGameplayData>(GetScrollViewWithScrollbar(0), CreateGameplayItem);
		RefreshGameplayList();
		GetItem(8).SetUIActive(!CanUnfold);
		if (OpenParam is IRegionalTerminalBarItemParams { IsUnfold: not null } regionalTerminalBarItemParams)
		{
			FoldState = !CanUnfold || regionalTerminalBarItemParams.IsUnfold != true;
		}
		else
		{
			FoldState = !CanUnfold || RegionalTerminalModel.Instance.BarFoldState;
		}
		RefreshState();
	}

	public void BeforeShow()
	{
		RefreshGameplayList();
		RefreshState();
		EventSystem.Instance.Add<int, bool>(EEventName.RegionalTerminalGameplayPinUpdate, OnGameplayPinUpdate);
		EventSystem.Instance.Add(EEventName.AreaMapGroupIdChanged, (Action)OnAreaMapGroupIdChanged);
	}

	public void BeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RegionalTerminalGameplayPinUpdate, (Delegate)new Action<int, bool>(OnGameplayPinUpdate));
		EventSystem.Instance.Remove(EEventName.AreaMapGroupIdChanged, (Action)OnAreaMapGroupIdChanged);
	}

	private void OnGameplayPinUpdate(int i, bool b)
	{
		RefreshGameplayList();
		RefreshState();
	}

	private void OnAreaMapGroupIdChanged()
	{
		RefreshGameplayList();
		RefreshState();
		if (!FoldState && IsGameplayListShow)
		{
			LevelSequencePlayer.StopSequenceByKey("Close", needEvent: true);
			AnimState = true;
			LevelSequencePlayer.PlayOrReplaySequenceByName("Start");
		}
	}

	private void OnSequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			RefreshState();
		}
		AnimState = false;
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		UUIInturnAnimController val = LayoutGameplay?.GetGenericLayout()?.GetUiAnimController();
		if (val != null)
		{
			val.AnimName = eventName;
			val.Play("", -1, false);
		}
	}

	private RegionalTerminalBarGameplayItem CreateGameplayItem()
	{
		return new RegionalTerminalBarGameplayItem();
	}

	private void OnClickButtonFold()
	{
		if (!AnimState)
		{
			AreaTerminalOpenLogEvent areaTerminalOpenLogEvent = new AreaTerminalOpenLogEvent();
			areaTerminalOpenLogEvent.i_type = 2;
			LogReportController.Instance.LogReport(areaTerminalOpenLogEvent);
			FoldState = true;
			RegionalTerminalModel.Instance.BarFoldState = FoldState;
			LevelSequencePlayer.StopSequenceByKey("Start", needEvent: true);
			AnimState = true;
			LevelSequencePlayer.PlayOrReplaySequenceByName("Close");
		}
	}

	private void OnClickButtonUnfold()
	{
		if (!CanUnfold)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Terminal_Area_UnlockTip");
		}
		else if (!AnimState)
		{
			AreaTerminalOpenLogEvent areaTerminalOpenLogEvent = new AreaTerminalOpenLogEvent();
			areaTerminalOpenLogEvent.i_type = 1;
			LogReportController.Instance.LogReport(areaTerminalOpenLogEvent);
			FoldState = false;
			RegionalTerminalModel.Instance.BarFoldState = FoldState;
			RefreshState();
			LevelSequencePlayer.StopSequenceByKey("Close", needEvent: true);
			AnimState = true;
			LevelSequencePlayer.PlayOrReplaySequenceByName("Start");
			List<RegionalTerminalBarGameplayItem> scrollItemList = LayoutGameplay.GetScrollItemList();
			if (scrollItemList.Count > 0)
			{
				UiNavigationNewController.Instance.SetNavigationFocusForView(scrollItemList[0].GetRootItem());
			}
		}
	}

	private void OnClickButtonMenu()
	{
		LogReportController.Instance.LogReport(new AreaTerminalOpenSettingsLogEvent());
		RegionalTerminalController.Instance.OpenTerminalOverviewView();
	}

	private void RefreshGameplayList()
	{
		CurrentDataList = RegionalTerminalModel.Instance.GetGameplayDataList();
		IsGameplayListShow = CurrentDataList.Count > 0;
		if (IsGameplayListShow)
		{
			CanUnfold = true;
			LayoutGameplay.RefreshByData(CurrentDataList);
		}
		HasShowGameplayRedDot = false;
		HasTerminalRedDot = false;
		foreach (RegionalTerminalGameplayData value in RegionalTerminalModel.Instance.GameplayDataMap.Values)
		{
			if (CurrentDataList.Contains(value))
			{
				if (value.GetRedDotState())
				{
					HasShowGameplayRedDot = true;
				}
			}
			else if (value.GetShowState())
			{
				CanUnfold = true;
				if (value.GetRedDotState())
				{
					HasTerminalRedDot = true;
					break;
				}
			}
		}
		RefreshRedDot();
	}

	private void RefreshState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!FoldState);
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(!FoldState);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(FoldState);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(IsGameplayListShow && !FoldState);
	}

	private void RefreshRedDot()
	{
		GetItem(6).SetUIActive(HasTerminalRedDot);
		GetItem(9).SetUIActive(HasShowGameplayRedDot || HasTerminalRedDot);
	}

	public void SetWorldMapSelfShow(EWorldMapShowMode showMode)
	{
		ShowMode = showMode;
	}

	public void RefreshWorldMapSelfShow(EWorldMapShowMode showMode)
	{
		SetUiActive(IsAvailableShow());
	}

	public bool IsAvailableShow()
	{
		return ShowMode == EWorldMapShowMode.Default;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "BarItem")
		{
			int num = int.Parse(configParams[1]);
			for (int i = 0; i < CurrentDataList.Count; i++)
			{
				if (CurrentDataList[i].Id == num)
				{
					UUIItem val = LayoutGameplay?.GetGenericLayout()?.GetLayoutItemByIndex(i)?.GetRootItem();
					if (val == null)
					{
						return null;
					}
					return new UUIItem[2] { val, val };
				}
			}
		}
		return null;
	}
}
