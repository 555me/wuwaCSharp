using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRandomEventView(UiViewInfo info) : UiViewBase(info)
{
	private class ERoguelikeRandomEventViewDefine
	{
		public const int EventContainer = 0;

		public const int EventItem = 1;

		public const int BtnConfirm = 2;

		public const int BgPanel = 3;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public RoguelikeChooseData data;

		public RoguelikeRandomEventView _003C_003E4__this;
	}

	public List<RoguelikeRandomEventItem> EventItemList = new List<RoguelikeRandomEventItem>();

	public List<UUIItem> EventActorList = new List<UUIItem>();

	public TimerHandle DelayShowTimerId;

	public RoguelikeRandomEventItem LastSelectItem;

	public GenericLayout<RoguelikeRandomEventItem, RogueGainEntry> GenericLayout;

	public LevelSequencePlayer LevelSequencePlayer;

	private readonly bool IsEnd;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(EEventName.RoguelikeChooseDataResult, RoguelikeChooseDataResult);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeChooseDataResult, (Delegate)new Action<RogueGainEntry, RogueGainEntry, bool, int, RoguelikeChooseDataResultResponse>(RoguelikeChooseDataResult));
	}

	protected void OnBtnConfirm()
	{
		RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Event);
	}

	protected override void OnStart()
	{
		GenericLayout = new GenericLayout<RoguelikeRandomEventItem, RogueGainEntry>((UUILayoutBase)(object)GetVerticalLayout(0), CreateElement);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private RoguelikeRandomEventItem CreateElement()
	{
		return new RoguelikeRandomEventItem
		{
			OnSelectHandle = OnSelectHandle
		};
	}

	protected void RoguelikeChooseDataResult(RogueGainEntry newRogueGainEntry, RogueGainEntry oldRogueGainEntry, bool isSuccess, int bindId, RoguelikeChooseDataResultResponse response)
	{
		RoguelikeChooseData data = RoguelikeModel.Instance.GetRoguelikeChooseDataById(-2);
		if (bindId != data?.Index)
		{
			return;
		}
		RoguelikeController.Instance.CreateCloseViewCallBack(response, (bool? _) =>
		{
			RogueSelectResult rogueSelectResult = new RogueSelectResult(RoguelikeModel.Instance.RogueInfo.PhantomEntry, oldRogueGainEntry, null)
			{
				CallBack = () =>
				{
					UpdateEventList(data, isPlayPlot: false);
				}
			};
			if (rogueSelectResult.GetNewUnlockAffixEntry().Count > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.CommonSelectResultView, rogueSelectResult);
			}
			else if (!CheckEventRoleBuff(() =>
			{
				UpdateEventList(data, isPlayPlot: false);
			}) && !IsEnd)
			{
				UpdateEventList(data, isPlayPlot: false);
			}
		})?.Invoke(null);
	}

	protected void OnSelectHandle(RoguelikeRandomEventItem item, EToggleState state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (LastSelectItem != null && LastSelectItem != item && (int)state == 1)
		{
			LastSelectItem.SetToggleState(isSelected: false);
		}
		LastSelectItem = item;
		bool isSelect = false;
		GenericLayout?.GetLayoutItemList().ForEach((RoguelikeRandomEventItem eventItem) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)eventItem.GetToggleState() == 1)
			{
				isSelect = true;
			}
		});
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(isSelect);
	}

	protected override void OnBeforeShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(false);
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(false);
		RoguelikeChooseData data = RoguelikeModel.Instance.GetRoguelikeChooseDataById(-2);
		if (!CheckEventRoleBuff(() =>
		{
			UpdateEventList(data);
		}))
		{
			UpdateEventList(data);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventItemList.ForEach((RoguelikeRandomEventItem item) =>
		{
			item.Destroy();
		});
		if (DelayShowTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayShowTimerId);
		}
		EventItemList.Clear();
		EventActorList.Clear();
		((IRoguelikeRandomEventOpenParam)OpenParam).SelectCallback?.Invoke((LastSelectItem != null) ? LastSelectItem.Data.ConfigId : 0);
	}

	public void UpdateEventList(RoguelikeChooseData data, bool isPlayPlot = true)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass19_0();
		CS_0024_003C_003E8__locals4.data = data;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		bool flag = CS_0024_003C_003E8__locals4.data.RogueGainEntryList.Count == 0;
		SetPanelActive(isActive: false);
		if (flag)
		{
			CloseMe();
		}
		else
		{
			UniTaskExtensions.AsTask(EventFunc());
		}
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass19_0._003C_003CUpdateEventList_003Eg__EventFunc_007C0_003Ed))]
		UniTask EventFunc()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass19_0._003C_003CUpdateEventList_003Eg__EventFunc_007C0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass19_0._003C_003CUpdateEventList_003Eg__EventFunc_007C0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private void SetPanelActive(bool isActive)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(isActive);
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(isActive);
	}

	private bool CheckEventRoleBuff(Action? callback = null)
	{
		RoguelikeChooseData roguelikeChooseDataById = RoguelikeModel.Instance.GetRoguelikeChooseDataById(-3);
		if (roguelikeChooseDataById != null && roguelikeChooseDataById.IsSelect != true && roguelikeChooseDataById.Layer == RoguelikeModel.Instance.CurRoomCount)
		{
			roguelikeChooseDataById.CallBack = callback;
			UiManager.Instance.OpenView(EUiViewName.RoleBuffSelectView, roguelikeChooseDataById);
			return true;
		}
		return false;
	}
}
