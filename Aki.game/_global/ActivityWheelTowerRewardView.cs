using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityWheelTowerRewardView : UiViewBase
{
	private class RewardTabItem : GridProxyAbstract<int>
	{
		private int Diff = -1;

		private Action<int>? ToggleClickCallback;

		protected override void OnRegisterComponent()
		{
			int num = 4;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIExtendToggle));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUIText));
			num2++;
			span[num2] = (3, typeof(UUIText));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action<EToggleState>(OnClickToggle));
			BtnBindInfo = list2;
		}

		protected override void OnStart()
		{
			UUIExtendToggle toggle = GetExtendToggle(0);
			toggle.CanExecuteChange.Bind((Func<bool>)(() =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Invalid comparison between Unknown and I4
				return (int)toggle.ToggleState != 1;
			}));
			WheelTowerModel.Instance.ActivityData.RecordReadReward();
		}

		public override void Refresh(int diff, bool isSelected, int gridIndex)
		{
			Diff = diff;
			bool flag = diff == 1;
			string text = (flag ? "WheelBattleMode_Endless" : "WheelBattleMode_Normal");
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
			WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
			EFilterMode filterMode = ((!flag) ? EFilterMode.Normal : EFilterMode.Endless);
			int totalRewardProgress = activityData.GetTotalRewardProgress(filterMode);
			int currentRewardProgress = activityData.GetCurrentRewardProgress(filterMode);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelBattleMode_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentRewardProgress, totalRewardProgress }));
			bool uIActive = activityData.HasAnyRewardCanReceive(filterMode);
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}

		public void SetToggleClickCallback(Action<int> callback)
		{
			ToggleClickCallback = callback;
		}

		public void SetToggleStateForce(bool isSelected, bool fireEvent)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), fireEvent, false, false);
			}
		}

		public override void OnDeselected(bool fireEvent)
		{
			SetToggleStateForce(isSelected: false, fireEvent: false);
		}

		private void OnClickToggle(EToggleState state)
		{
			ToggleClickCallback?.Invoke(Diff);
		}
	}

	private class RewardItem : GridProxyAbstract<int>
	{
		private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

		private Action? OnClickReceiveCallback;

		protected override void OnRegisterComponent()
		{
			int num = 7;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			num2++;
			span[num2] = (2, typeof(UUIHorizontalLayout));
			num2++;
			span[num2] = (3, typeof(UUIItem));
			num2++;
			span[num2] = (4, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (5, typeof(UUIItem));
			num2++;
			span[num2] = (6, typeof(UUIItem));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (4, new Action(OnClickReceive));
			BtnBindInfo = list2;
		}

		protected override void OnStart()
		{
			RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(2), () => new CommonItemSmallItemGrid());
		}

		public override void Refresh(int rewardId, bool isSelected, int gridIndex)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			Nullable rewardConfigById = WheelTowerConfig.Instance.GetRewardConfigById(rewardId);
			if (rewardConfigById.HasValue)
			{
				UUIText? text = GetText(0);
				NewTowerScoreReward value;
				if (text != null)
				{
					value = rewardConfigById.Value;
					text.ShowTextNew(value.Desc);
				}
				RewardConfig instance = RewardConfig.Instance;
				value = rewardConfigById.Value;
				List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.DropId);
				RewardLayout?.RefreshByData(dropPackagePreviewItemList);
				WheelTowerData? activityData = WheelTowerModel.Instance.ActivityData;
				bool flag = activityData.IsRewardCanReceive(rewardId);
				bool flag2 = activityData.IsRewardCompleted(rewardId);
				UUIButtonComponent? button = GetButton(4);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
				}
				UUIItem? item = GetItem(6);
				if (item != null)
				{
					item.SetUIActive(flag2);
				}
				UUIItem? item2 = GetItem(5);
				if (item2 != null)
				{
					item2.SetUIActive(!flag && !flag2);
				}
			}
		}

		public void SetOnClickReceiveCallback(Action callback)
		{
			OnClickReceiveCallback = callback;
		}

		private void OnClickReceive()
		{
			OnClickReceiveCallback?.Invoke();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityWheelTowerRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityWheelTowerRewardView activityWheelTowerRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityWheelTowerRewardView.Caption = new PopupCaptionItem();
					UniTask val = activityWheelTowerRewardView.Caption.CreateThenShowByActorAsync(((UActorComponent)activityWheelTowerRewardView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				activityWheelTowerRewardView.TabScroll = new GenericScrollViewNew<RewardTabItem, int>(activityWheelTowerRewardView.GetScrollViewWithScrollbar(1), activityWheelTowerRewardView.CreateTabItem);
				activityWheelTowerRewardView.RewardScroll = new GenericScrollViewNew<RewardItem, int>(activityWheelTowerRewardView.GetScrollViewWithScrollbar(3), activityWheelTowerRewardView.CreateRewardItem);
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

	private GenericScrollViewNew<RewardTabItem, int>? TabScroll;

	private GenericScrollViewNew<RewardItem, int>? RewardScroll;

	private bool IsEndless;

	public ActivityWheelTowerRewardView(UiViewInfo viewInfo)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TabScroll?.RefreshByData(WheelTowerDiffList, () =>
		{
			TabScroll.GetScrollItemByIndex(0)?.SetToggleStateForce(isSelected: true, fireEvent: true);
		}, playGridAnim: true);
		Caption?.SetCloseCallBack(() =>
		{
			CloseMe();
		});
	}

	private void RefreshRewardScroll()
	{
		WheelTowerData data = WheelTowerModel.Instance.ActivityData;
		NewTowerClimbingLevelRecord levelRecord = data.GetLevelRecord(IsEndless);
		IReadOnlyList<NewTowerScoreReward> rewardConfigListByLevelId = WheelTowerConfig.Instance.GetRewardConfigListByLevelId(levelRecord.LevelId);
		if (rewardConfigListByLevelId == null)
		{
			RewardScroll?.RefreshByData(Array.Empty<int>());
			return;
		}
		List<int> data2 = NoLinq.OrderByThenByToList<int, int, int>((IEnumerable<int>)NoLinq.SelectToList<NewTowerScoreReward, int>((IEnumerable<NewTowerScoreReward>)rewardConfigListByLevelId, (Func<NewTowerScoreReward, int>)((NewTowerScoreReward config) => config.Id)), (Func<int, int>)GetPriority, (Func<int, int>)((int id) => id));
		RewardScroll?.RefreshByData(data2, null, playGridAnim: true);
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

	private RewardTabItem CreateTabItem()
	{
		RewardTabItem rewardTabItem = new RewardTabItem();
		rewardTabItem.SetToggleClickCallback(ToggleCallBack);
		return rewardTabItem;
	}

	private void ToggleCallBack(int diff)
	{
		TabScroll?.SelectGridProxy(diff);
		IsEndless = diff == 1;
		RefreshRewardScroll();
	}

	private RewardItem CreateRewardItem()
	{
		RewardItem rewardItem = new RewardItem();
		rewardItem.SetOnClickReceiveCallback(ReceiveCallback);
		return rewardItem;
	}

	private void ReceiveCallback()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestTaskReceive(IsEndless), (Action)(() =>
		{
			TabScroll?.GetGenericLayout()?.RefreshWithoutDataSync();
			RefreshRewardScroll();
		}));
	}

	static ActivityWheelTowerRewardView()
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
