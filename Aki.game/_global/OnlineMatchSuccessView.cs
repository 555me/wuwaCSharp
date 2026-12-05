using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

public class OnlineMatchSuccessView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EOnlineMatchSuccessView
	{
		RoleTexture,
		PlayerName,
		HandleBtn,
		ApplySprite,
		MoreSprite,
		CountDown,
		CountDownProgressBar,
		MultipleApplyText,
		CancelBtn,
		ApplyItem,
		RoleTItem,
		ProgressBarItem
	}

	private float CountDownNumber = -1f;

	private int CountDownNumberMax = -1;

	private UUIText? CountDown;

	private UUISprite? CountDownBar;

	private bool IsTick = true;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHandleBtn));
		num++;
		span2[num] = (8, new Action(OnClickCancelBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		((ULGUIBehaviour)GetButton(8)).GetRootComponent().SetUIActive(true);
		CountDown = GetText(5);
		CountDownBar = GetSprite(6);
		int value = ConfigCommonParamById.GetIntConfig("match_confirm_time_out_seconds").Value;
		CountDownNumber = value;
		CountDownNumberMax = value;
		GetItem(9).SetUIActive(true);
		GetItem(10).SetUIActive(false);
		RefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
	}

	protected override void OnTick(float delta)
	{
		if (IsTick)
		{
			CountDownNumber -= delta * (float)TimeUtil.Instance.Millisecond;
			if (CountDownNumber <= 0f)
			{
				IsTick = false;
				CloseMe();
			}
			else
			{
				CountDown.SetText(TimeUtil.Instance.GetCoolDown(CountDownNumber), true);
				CountDownBar.SetFillAmount(CountDownNumber / (float)CountDownNumberMax);
			}
		}
	}

	private void RefreshView()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(3);
		UUIItem? item2 = GetItem(4);
		item.SetUIActive(true);
		item2.SetUIActive(false);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalText(text, "MatchingSuccess");
		UUIText? text2 = GetText(7);
		int matchingId = InstanceDungeonEntranceModel.Instance.GetMatchingId();
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(matchingId).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null);
		text2.SetText(localTextNew, true);
		CountDown.SetText(TimeUtil.Instance.GetCoolDown(CountDownNumber), true);
		CountDownBar.SetFillAmount(CountDownNumber / (float)CountDownNumberMax);
	}

	private void ShowMatchSuccess()
	{
		((ULGUIBehaviour)GetButton(8)).GetRootComponent().SetUIActive(false);
		((ULGUIBehaviour)GetButton(2)).GetRootComponent().SetUIActive(false);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalText(text, "MatchingTeleport");
		((UUIItem)GetText(7)).SetUIActive(false);
		((UUIItem)CountDown).SetUIActive(false);
		((UUIItem)CountDownBar).SetUIActive(false);
	}

	private void OnMatchingChange()
	{
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.Waiting:
			ShowMatchSuccess();
			break;
		case EInstanceMatchState.Matching:
			ScrollingTipsController.Instance.ShowTipsById("MatchingOtherCancel");
			IsTick = false;
			CloseMe();
			break;
		default:
			IsTick = false;
			CloseMe();
			break;
		}
	}

	private void OnClickHandleBtn()
	{
		InstanceDungeonEntranceController.Instance.MatchConfirmRequest(isAccept: true);
		IsTick = false;
		ShowMatchSuccess();
	}

	private void OnClickCancelBtn()
	{
		InstanceDungeonEntranceController.Instance.MatchConfirmRequest(isAccept: false);
		InstanceDungeonModel.Instance.ResetData();
		CloseMe();
	}
}
