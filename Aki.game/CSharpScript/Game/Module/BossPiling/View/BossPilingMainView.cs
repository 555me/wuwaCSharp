using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BossPiling.View.Item;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingMainView(UiViewInfo info) : UiTickViewBase(info)
{
	private enum EDefine
	{
		TexBossMain,
		CaptionItem,
		SvBossSelect,
		Content,
		BossItem,
		PanelReward,
		BtnConfirm,
		TxtDefeatNum
	}

	private const int BOSS_PILING_HELP_ID = 551;

	private BossPilingActivityData ActivityData;

	private PopupCaptionItem CaptionItem;

	private ButtonItem RewardBtn;

	private GenericLayout<BossPilingBossTabItem, BossPilingLevelInfo> Layout;

	private int CurSelected;

	private bool NeedTick = true;

	private LevelSequencePlayer LevelSequence;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickedConfirm));
		BtnBindInfo = list2;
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
		LevelSequence = new LevelSequencePlayer(GetRootItem());
		ActivityData = BossPilingModel.Instance.GetActivityData();
		ActivityData.RefreshUnlockState();
		CaptionItem = new PopupCaptionItem(GetItem(1));
		CaptionItem.SetCloseCallBack(OnClickedClose);
		CaptionItem.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(551);
		});
		bool flag = BossPilingModel.Instance.CheckIsBossPiling();
		CaptionItem.SetHomeBtnShowState(!flag);
		RewardBtn = new ButtonItem(GetItem(5));
		RewardBtn.SetFunction((int _) =>
		{
			UiManager.Instance.OpenView(EUiViewName.BossPilingTaskView);
		});
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
		Func<BossPilingBossTabItem> gridProxyCreateFunction = CreateBossItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		Layout = new GenericLayout<BossPilingBossTabItem, BossPilingLevelInfo>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		CurSelected = ActivityData.GetFirstSelectLevel();
	}

	protected override void OnBeforeShow()
	{
		RefreshRewardBtn();
		List<BossPilingLevelInfo> allLevelInfo = ActivityData.GetAllLevelInfo();
		Layout.RefreshByData(allLevelInfo, null, playGridAnim: true);
		RefreshPanel();
	}

	protected override void OnBeforeHide()
	{
		ActivityData.ClearLevelRedDot();
		RewardBtn.UnBindRedDot();
	}

	protected override void OnTick(float delta)
	{
		if (!NeedTick)
		{
			return;
		}
		List<BossPilingBossTabItem> layoutItemList = Layout.GetLayoutItemList();
		bool flag = false;
		foreach (BossPilingBossTabItem item in layoutItemList)
		{
			bool flag2 = item.OnTick();
			flag |= flag2;
		}
		if (!flag && layoutItemList.Count > 0)
		{
			NeedTick = false;
		}
	}

	protected void RefreshRewardBtn()
	{
		RewardBtn.BindRedDot(ERedDotName.BossPilingReward);
		List<int> taskNumState = ActivityData.GetTaskNumState();
		RewardBtn.SetText($"{taskNumState[0]}/{taskNumState[1]}");
	}

	protected void RefreshPanel()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelInfo = BossPilingConfig.Instance.GetLevelInfo(CurSelected);
		if (!levelInfo.HasValue)
		{
			return;
		}
		LevelSequence.PlayOrReplaySequenceByName("Switch");
		BossPilingLevelInfo levelInfo2 = ActivityData.GetLevelInfo(CurSelected);
		FColor changeColor = ((UUIItem)GetText(7)).changeColor;
		BossPilingLevels value = levelInfo.Value;
		SetTextureByPath(value.Bg, GetTexture(0));
		if (levelInfo2.BossHp == 0)
		{
			UUIText? text = GetText(7);
			if (text != null)
			{
				Nullable val = changeColor;
				((UUIItem)text).SetChangeColor(true, ref val);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "BossPilingActivity_Main05");
		}
		else
		{
			UUIText? text2 = GetText(7);
			if (text2 != null)
			{
				Nullable val = changeColor;
				((UUIItem)text2).SetChangeColor(false, ref val);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "BossPilingActivity_Main04", new _003C_003Ez__ReadOnlySingleElementList<object>(levelInfo2.BossHp));
		}
	}

	private BossPilingBossTabItem CreateBossItem()
	{
		return new BossPilingBossTabItem
		{
			IsSelectOnCb = GetToggleStateSelected,
			OnToggleStateChangeFunction = OnToggleStateChange
		};
	}

	private bool GetToggleStateSelected(int level)
	{
		return CurSelected == level;
	}

	private void OnToggleStateChange(int id)
	{
		CurSelected = id;
		Layout.RefreshWithoutDataSync();
		RefreshPanel();
	}

	private void OnClickedConfirm()
	{
		UiManager.Instance.OpenView(EUiViewName.BossPilingLevelView, CurSelected);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		BossPilingModel.Instance.CloseActivityView(closeActivities);
	}

	private void OnClickedClose()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (WorldMapModel.Instance.IsPlayerInBigWorldInstanceDungeon())
		{
			CloseMe();
		}
		else
		{
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
		}
	}
}
