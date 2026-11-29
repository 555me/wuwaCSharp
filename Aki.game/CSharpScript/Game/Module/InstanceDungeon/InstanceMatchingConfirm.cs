using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceMatchingConfirm : UiViewBase
{
	private static class EInstanceMatchingConfirmComponent
	{
		public const int TextTips = 0;

		public const int TextContent = 1;

		public const int BtnCancel = 2;

		public const int BtnConfirm = 3;

		public const int WaitingItem = 4;
	}

	private int ConfirmTime;

	private TimerHandle? Timer;

	private const int ONE_SECONDS = 1000;

	public InstanceMatchingConfirm(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickBtnCancel));
		num++;
		span2[num] = (3, new Action(OnClickBtnConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonEntranceModel.Instance.GetMatchingId()).Value;
		ShowConfirmState(ConfigMultiTextLang.GetLocalTextNew(value.MapName, (string)null));
		ChildPopView?.PopItem?.SetMaskResponsibleState(state: false);
		ChildPopView?.PopItem?.OverrideBackBtnCallBack(() =>
		{
			InstanceDungeonEntranceController.Instance.MatchConfirmRequest(isAccept: false);
			InstanceDungeonModel.Instance.ResetData();
			CloseMe();
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnMatchingChange, (Action)OnMatchingChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnMatchingChange, (Action)OnMatchingChange);
	}

	protected override void OnBeforeDestroy()
	{
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
		}
		Timer = null;
		ConfirmTime = 0;
	}

	private void OnMatchingChange()
	{
		switch (InstanceDungeonEntranceModel.Instance.GetMatchingState())
		{
		case EInstanceMatchState.Waiting:
			ShowWaitState();
			break;
		case EInstanceMatchState.Default:
		case EInstanceMatchState.Matching:
		case EInstanceMatchState.ConfirmToReady:
			CloseMe();
			break;
		case EInstanceMatchState.MatchConfirm:
			break;
		}
	}

	private void TimerHandle(float _)
	{
		if (InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.MatchConfirm && Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
			Timer = null;
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(0), "MatchingCoolDown", new _003C_003Ez__ReadOnlySingleElementList<object>(TimeUtil.Instance.GetCoolDown(ConfirmTime--)));
		}
	}

	public void ShowConfirmState(string instanceName)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		ConfirmTime = ConfigCommonParamById.GetIntConfig("match_confirm_time_out_seconds").Value;
		LguiUtil.Instance.SetLocalText(GetText(0), "MatchingCoolDown", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfirmTime--.ToString()));
		LguiUtil.Instance.SetLocalText(GetText(1), "MatchingContext", new _003C_003Ez__ReadOnlySingleElementList<object>(instanceName));
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		((ULGUIBehaviour)GetButton(2)).GetRootComponent().SetUIActive(true);
		((ULGUIBehaviour)GetButton(3)).GetRootComponent().SetUIActive(true);
		GetItem(4).SetUIActive(false);
		if (Timer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(Timer);
			Timer = null;
		}
		Timer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)TimerHandle, 1000f, 1f, (Stat)null, (string)null, true);
	}

	public void ShowWaitState()
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		((ULGUIBehaviour)GetButton(2)).GetRootComponent().SetUIActive(false);
		((ULGUIBehaviour)GetButton(3)).GetRootComponent().SetUIActive(false);
		GetItem(4).SetUIActive(true);
		ChildPopView?.PopItem.SetMaskResponsibleState(state: false);
		ChildPopView?.PopItem.SetBackBtnShowState(state: false);
	}

	private void OnClickBtnCancel()
	{
		InstanceDungeonEntranceController.Instance.MatchConfirmRequest(isAccept: false);
		InstanceDungeonModel.Instance.ResetData();
	}

	private void OnClickBtnConfirm()
	{
		InstanceDungeonEntranceController.Instance.MatchConfirmRequest(isAccept: true);
		ShowWaitState();
	}
}
