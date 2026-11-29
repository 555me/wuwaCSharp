using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FriendApplyView : UiTickViewBase
{
	private class EFriendApplyView
	{
		public const int RoleTexture = 0;

		public const int PlayerName = 1;

		public const int HandleBtn = 2;

		public const int ApplySprite = 3;

		public const int MoreSprite = 4;

		public const int CountDown = 5;

		public const int CountDownProgressBar = 6;

		public const int MultipleApplyText = 7;

		public const int CancelBtn = 8;
	}

	private UUIText? CountDown;

	private UUISprite? CountDownBar;

	private bool HaveClosed;

	private List<int>? ToBeAddedPlayerIdList;

	public FriendApplyView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		ToBeAddedPlayerIdList = OpenParam as List<int>;
		CountDown = GetText(5);
		CountDownBar = GetSprite(6);
		ResetTime();
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.FriendMultipleApplyView))
		{
			UiManager.Instance.CloseView(EUiViewName.FriendMultipleApplyView);
		}
	}

	protected override void OnTick(float delta)
	{
		List<FriendApplyData> applyViewDataList = FriendModel.Instance.GetApplyViewDataList(ToBeAddedPlayerIdList);
		if (applyViewDataList.Count == 0 || applyViewDataList[0].ApplyTimeLeftTime < 0.0)
		{
			if (!HaveClosed)
			{
				CloseMe();
				HaveClosed = true;
			}
		}
		else
		{
			CountDown.SetText(TimeUtil.Instance.GetCoolDown(applyViewDataList[0].ApplyTimeLeftTime), true);
			CountDownBar.SetFillAmount((float)(applyViewDataList[0].ApplyTimeLeftTime / (double)FriendModel.Instance.ApplyCdTime));
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshFriendApplicationRedDot, (Action)CallServerNotifyFriendApply);
		EventSystem.Instance.Add<int>(EEventName.FriendOnMultiItemAction, HandleFriendOnMultiItemAction);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshFriendApplicationRedDot, (Action)CallServerNotifyFriendApply);
		EventSystem.Instance.Remove(EEventName.FriendOnMultiItemAction, (Delegate)new Action<int>(HandleFriendOnMultiItemAction));
	}

	private void ResetTime()
	{
		List<FriendApplyData> applyViewDataList = FriendModel.Instance.GetApplyViewDataList(ToBeAddedPlayerIdList);
		if (applyViewDataList.Count == 0)
		{
			return;
		}
		foreach (FriendApplyData item in applyViewDataList)
		{
			item.ApplyTimeLeftTime = TimeUtil.Instance.GetServerTime();
		}
	}

	private void RefreshView()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		List<FriendApplyData> applyViewDataList = FriendModel.Instance.GetApplyViewDataList(ToBeAddedPlayerIdList);
		if (applyViewDataList.Count == 0)
		{
			Hide();
			return;
		}
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		UUIText text = GetText(7);
		if (applyViewDataList.Count == 1)
		{
			item.SetUIActive(true);
			item2.SetUIActive(false);
			LguiUtil.Instance.SetLocalText(text, "TowerDefence_friendOnly");
			UUIButtonComponent? button = GetButton(8);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			}
		}
		else
		{
			item.SetUIActive(false);
			item2.SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "TowerDefence_friendMore", new _003C_003Ez__ReadOnlySingleElementList<object>(applyViewDataList.Count));
			UUIButtonComponent? button2 = GetButton(8);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			}
		}
		FriendApplyData friendApplyData = applyViewDataList[0];
		FriendData applyPlayerData = friendApplyData.ApplyPlayerData;
		GetText(1).SetText(applyPlayerData.PlayerName, true);
		CountDown.SetText(TimeUtil.Instance.GetCoolDown(friendApplyData.ApplyTimeLeftTime), true);
		CountDownBar.SetFillAmount((float)(friendApplyData.ApplyTimeLeftTime / (double)FriendModel.Instance.ApplyCdTime));
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(applyPlayerData.PlayerHeadPhoto);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.Card;
		}
		string text2 = (string)obj;
		if (!string.IsNullOrEmpty(text2))
		{
			SetTextureByPath(text2, GetTexture(0));
		}
		UUIButtonComponent? button3 = GetButton(8);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void OnClickHandleBtn()
	{
		List<FriendApplyData> applyViewDataList = FriendModel.Instance.GetApplyViewDataList(ToBeAddedPlayerIdList);
		if (applyViewDataList.Count < 1)
		{
			UiManager.Instance.CloseView(EUiViewName.FriendMultipleApplyView);
		}
		else if (applyViewDataList.Count == 1)
		{
			FriendData applyPlayerData = applyViewDataList[0].ApplyPlayerData;
			FriendController.Instance.RequestFriendApplyHandle(new List<int> { applyPlayerData.PlayerId }, (FriendApplyOperator)0);
		}
		else if (UiManager.Instance.IsViewOpen(EUiViewName.FriendMultipleApplyView))
		{
			UiManager.Instance.CloseView(EUiViewName.FriendMultipleApplyView);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.FriendMultipleApplyView, applyViewDataList);
		}
	}

	private void OnClickCancelBtn()
	{
		List<FriendApplyData> applyViewDataList = FriendModel.Instance.GetApplyViewDataList(ToBeAddedPlayerIdList);
		if (applyViewDataList.Count < 1)
		{
			UiManager.Instance.CloseView(EUiViewName.OnlineMultipleApplyView);
			return;
		}
		List<int> list = new List<int>();
		foreach (FriendApplyData item in applyViewDataList)
		{
			FriendData applyPlayerData = item.ApplyPlayerData;
			if (applyPlayerData != null)
			{
				list.Add(applyPlayerData.PlayerId);
			}
		}
		FriendController.Instance.RequestFriendApplyHandle(list, (FriendApplyOperator)1);
	}

	private void CallServerNotifyFriendApply()
	{
		ResetTime();
		RefreshView();
	}

	private void HandleFriendOnMultiItemAction(int playerId)
	{
		if (ToBeAddedPlayerIdList != null)
		{
			int num = ToBeAddedPlayerIdList.IndexOf(playerId);
			if (num != -1)
			{
				ToBeAddedPlayerIdList.RemoveAt(num);
			}
			RefreshView();
		}
	}
}
