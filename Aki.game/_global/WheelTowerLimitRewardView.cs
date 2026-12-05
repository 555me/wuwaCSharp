using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerLimitRewardView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerLimitRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerLimitRewardView wheelTowerLimitRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerLimitRewardView.Caption = new PopupCaptionItem();
					wheelTowerLimitRewardView.NormalTabItem = new WheelTowerLimitRewardTabItem();
					wheelTowerLimitRewardView.EndlessTabItem = new WheelTowerLimitRewardTabItem();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						wheelTowerLimitRewardView.Caption.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLimitRewardView.GetItem(0)).GetOwner()),
						wheelTowerLimitRewardView.NormalTabItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLimitRewardView.GetItem(2)).GetOwner()),
						wheelTowerLimitRewardView.EndlessTabItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerLimitRewardView.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				wheelTowerLimitRewardView.NormalTabItem.SetToggleClickCallback(wheelTowerLimitRewardView.ToggleCallBack);
				wheelTowerLimitRewardView.EndlessTabItem.SetToggleClickCallback(wheelTowerLimitRewardView.ToggleCallBack);
				wheelTowerLimitRewardView.RewardScroll = new GenericScrollViewNew<WheelTowerLimitRewardItem, int>(wheelTowerLimitRewardView.GetScrollViewWithScrollbar(4), wheelTowerLimitRewardView.CreateRewardItem);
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

	[StaticVariableRuleIgnore]
	private static readonly List<int> WheelTowerDiffList;

	private PopupCaptionItem? Caption;

	private WheelTowerLimitRewardTabItem? NormalTabItem;

	private WheelTowerLimitRewardTabItem? EndlessTabItem;

	private GenericScrollViewNew<WheelTowerLimitRewardItem, int>? RewardScroll;

	private UUIExtendToggle? CurrentTabToggle;

	private bool IsEndless;

	public WheelTowerLimitRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		NormalTabItem?.Refresh(WheelTowerDiffList[0]);
		EndlessTabItem?.Refresh(WheelTowerDiffList[1]);
		NormalTabItem?.SetToggleStateForce(isSelected: true, fireEvent: true);
		Caption?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
	}

	protected override void OnTick(float delta)
	{
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(WheelTowerModel.Instance.ActivityData, ConfigMultiTextLang.GetLocalTextNew("WheelTower_LimitReward_RemainTime", (string)null));
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		UUIText text = GetText(6);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
		}
		if (item && text != null)
		{
			text.SetText(item2, true);
		}
	}

	private void RefreshRewardScroll()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerData data = WheelTowerModel.Instance.ActivityData;
		NewTowerClimbingLevelRecord levelRecord = data.GetLevelRecord(IsEndless);
		IReadOnlyList<NewTowerScoreReward> rewardConfigListByLevelId = WheelTowerConfig.Instance.GetRewardConfigListByLevelId(levelRecord.LevelId);
		if (rewardConfigListByLevelId == null)
		{
			return;
		}
		List<NewTowerScoreReward> list = new List<NewTowerScoreReward>(rewardConfigListByLevelId);
		list.Sort((NewTowerScoreReward a, NewTowerScoreReward b) =>
		{
			int num = GetPriority(a.Id);
			int num2 = GetPriority(b.Id);
			return (num == num2) ? (a.Index - b.Index) : (num - num2);
		});
		List<int> list2 = new List<int>();
		foreach (NewTowerScoreReward item in list)
		{
			NewTowerScoreReward current = item;
			list2.Add(current.Id);
		}
		RewardScroll?.RefreshByData(list2, null, playGridAnim: true);
		int GetPriority(int id)
		{
			return data.GetTaskState(id) switch
			{
				EActivityTaskState.FinishedAndUnclaimed => 0, 
				EActivityTaskState.FinishedAndClaimed => 2, 
				_ => 1, 
			};
		}
	}

	private void ToggleCallBack(int diff, UUIExtendToggle toggle)
	{
		if (CurrentTabToggle != null)
		{
			CurrentTabToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		CurrentTabToggle = toggle;
		CurrentTabToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		IsEndless = diff == 1;
		RefreshRewardScroll();
	}

	private WheelTowerLimitRewardItem CreateRewardItem()
	{
		WheelTowerLimitRewardItem wheelTowerLimitRewardItem = new WheelTowerLimitRewardItem();
		wheelTowerLimitRewardItem.SetOnClickReceiveCallback(ReceiveCallback);
		return wheelTowerLimitRewardItem;
	}

	private void ReceiveCallback()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestTaskReceive(IsEndless), (Action)(() =>
		{
			NormalTabItem?.Refresh(WheelTowerDiffList[0]);
			EndlessTabItem?.Refresh(WheelTowerDiffList[1]);
			RefreshRewardScroll();
		}));
	}

	static WheelTowerLimitRewardView()
	{
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 0;
		num2++;
		span[num2] = 1;
		WheelTowerDiffList = list;
	}
}
