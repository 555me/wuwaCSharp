using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ShipTowerRewardView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int ItemCaption = 0;

		public const int LoopViewArea = 1;

		public const int LoopViewReward = 2;

		public const int ItemArea = 3;

		public const int ItemReward = 4;

		public const int CountDownText = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckIsNeedShowSeasonReview_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0075;
				}
				if (!UiManager.Instance.IsViewOpen(EUiViewName.ShipTowerView))
				{
					val = ShipTowerModel.Instance.CheckIsNeedShowSeasonReview().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIsNeedShowSeasonReview_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0075;
				}
				goto end_IL_0007;
				IL_0075:
				val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ShipTowerRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ShipTowerRewardView shipTowerRewardView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUILoopScrollViewComponent? loopScrollViewComponent;
				AActor owner;
				UUILoopScrollViewComponent? loopScrollViewComponent2;
				AActor owner2;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)shipTowerRewardView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0077;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00d5:
					val.GetResult();
					shipTowerRewardView.InitDataParam();
					shipTowerRewardView.PopupCaption = new PopupCaptionItem(shipTowerRewardView.GetItem(0));
					shipTowerRewardView.PopupCaption.SetCloseCallBack(shipTowerRewardView.CloseSelf);
					shipTowerRewardView.PopupCaption.SetHelpBtnActive(state: false);
					loopScrollViewComponent = shipTowerRewardView.GetLoopScrollViewComponent(1);
					owner = ((UActorComponent)shipTowerRewardView.GetItem(3)).GetOwner();
					shipTowerRewardView.AreaLoopView = new LoopScrollView<ShipTowerAreaItem, ShipTowerAreaItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), shipTowerRewardView.CreateAreaItem, isAsync: true);
					loopScrollViewComponent2 = shipTowerRewardView.GetLoopScrollViewComponent(2);
					owner2 = ((UActorComponent)shipTowerRewardView.GetItem(4)).GetOwner();
					shipTowerRewardView.RewardLoopView = new LoopScrollView<ShipTowerRewardItem, ShipTowerRewardItemData>(loopScrollViewComponent2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null), shipTowerRewardView.CreateRewardItem, isAsync: true);
					val2 = shipTowerRewardView.AreaLoopView.RefreshByDataAsync(shipTowerRewardView.AreaList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0077:
					val.GetResult();
					val2 = shipTowerRewardView.CheckIsNeedShowSeasonReview();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00d5;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PopupCaptionItem? PopupCaption;

	private LoopScrollView<ShipTowerAreaItem, ShipTowerAreaItemData>? AreaLoopView;

	private LoopScrollView<ShipTowerRewardItem, ShipTowerRewardItemData>? RewardLoopView;

	private List<ShipTowerAreaItemData> AreaList;

	private ShipTowerAreaItemData? SelectData;

	private bool IsPlayAnim = true;

	private TimerHandle? RefreshTimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUILoopScrollViewComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
	}

	private void InitDataParam()
	{
		AreaList = ShipTowerModel.Instance.GetAreaList();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckIsNeedShowSeasonReview_003Ed__12))]
	private UniTask CheckIsNeedShowSeasonReview()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckIsNeedShowSeasonReview_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckIsNeedShowSeasonReview_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EventOnActivitySequenceEmitEvent(string name)
	{
		if (name == "Start")
		{
			AreaLoopView?.SelectGridProxy(GetSelectAreaIndex());
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.ShipTowerRewardReceive, EventRewardReceive);
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, EventOnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ShipTowerRewardReceive, (Delegate)new Action<int>(EventRewardReceive));
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(EventOnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeShow()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		UpdateRemainTime();
		int num = 500;
		RefreshTimerHandle = TimerSystem.Instance.Forever((TTimerAction)OnTimerRefresh, (float)num, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeDestroy()
	{
	}

	private ShipTowerAreaItem CreateAreaItem()
	{
		return new ShipTowerAreaItem
		{
			ClickCallBack = OnAreaItemClick
		};
	}

	private ShipTowerRewardItem CreateRewardItem()
	{
		return new ShipTowerRewardItem
		{
			ClickCallBack = OnRewardItemClick
		};
	}

	private void OnAreaItemClick(ShipTowerAreaItemData data)
	{
		SelectData = data;
		RewardLoopView?.RefreshByData(data.RewardList, keepContentPosition: false, null, IsPlayAnim);
		IsPlayAnim = true;
	}

	private void OnRewardItemClick(ShipTowerRewardItemData data)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		List<ShipTowerRewardItemData> list = null;
		if (SelectData?.RewardList != null)
		{
			list = new List<ShipTowerRewardItemData>();
			foreach (ShipTowerRewardItemData reward in SelectData.RewardList)
			{
				if (reward.IsReceive)
				{
					list.Add(reward);
				}
			}
		}
		List<int> list2 = new List<int>();
		if (list != null)
		{
			foreach (ShipTowerRewardItemData item in list)
			{
				list2.Add(item.Id);
			}
		}
		UniTaskExtensions.Forget(ShipTowerModel.Instance.ReceiveAward(data.Id, list2.ToArray()));
	}

	private void OnTimerRefresh(float delta)
	{
		UpdateRemainTime();
		if (ShipTowerModel.Instance.TimeIsOver())
		{
			ClearTimer();
		}
	}

	private void ClearTimer()
	{
		if (RefreshTimerHandle != null)
		{
			TimerSystem.Instance.Remove(RefreshTimerHandle);
			RefreshTimerHandle = null;
		}
	}

	private int GetSelectAreaIndex()
	{
		if (!(OpenParam is ShipTowerRewardViewParams shipTowerRewardViewParams) || !shipTowerRewardViewParams.RewardId.HasValue)
		{
			return GetCanReceiveAwardIndex();
		}
		int value = shipTowerRewardViewParams.RewardId.Value;
		int index = -1;
		for (int i = 0; i < AreaList.Count; i++)
		{
			ShipTowerAreaItemData shipTowerAreaItemData = AreaList[i];
			if (shipTowerAreaItemData.RewardList == null)
			{
				continue;
			}
			bool flag = false;
			foreach (ShipTowerRewardItemData reward in shipTowerAreaItemData.RewardList)
			{
				if (reward.Id == value)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				index = i;
				break;
			}
		}
		return GetRangeIndex(index);
	}

	private int GetCanReceiveAwardIndex()
	{
		int index = -1;
		for (int i = 0; i < AreaList.Count; i++)
		{
			ShipTowerAreaItemData shipTowerAreaItemData = AreaList[i];
			if (shipTowerAreaItemData.RewardList == null)
			{
				continue;
			}
			bool flag = false;
			foreach (ShipTowerRewardItemData reward in shipTowerAreaItemData.RewardList)
			{
				if (reward.IsReceive)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				index = i;
				break;
			}
		}
		return GetRangeIndex(index);
	}

	private int GetRangeIndex(int index)
	{
		if (index == -1)
		{
			return 0;
		}
		return index;
	}

	private void UpdateRemainTime()
	{
		string rewardCountDownDesc = ShipTowerModel.Instance.GetRewardCountDownDesc();
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(rewardCountDownDesc, true);
		}
	}

	private void EventRewardReceive(int id)
	{
		if (SelectData != null)
		{
			AreaLoopView?.RefreshByData(AreaList, keepContentPosition: true, () =>
			{
				IsPlayAnim = false;
				AreaLoopView?.DeselectCurrentGridProxy();
				AreaLoopView?.SelectGridProxy(GetCanReceiveAwardIndex());
			});
		}
	}
}
