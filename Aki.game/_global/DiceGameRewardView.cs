using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameRewardView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EComponents
	{
		public const int CaptionComponent = 0;

		public const int RewardTabLayout = 1;

		public const int RewardTabTemplate = 2;

		public const int ContentRoot = 3;

		public const int BackgroundTexture = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRewardView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01b5;
					}
					UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals17.GetVerticalLayout(1);
					Func<DiceGameRewardTabItem> gridProxyCreateFunction = () => new DiceGameRewardTabItem(CS_0024_003C_003E8__locals17.OnTabSelected);
					AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(2)).GetOwner();
					CS_0024_003C_003E8__locals17.RewardTabs = new GenericLayout<DiceGameRewardTabItem, UiDynamicTab>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					CS_0024_003C_003E8__locals17.TabDataList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.DiceGameRewardView);
					CS_0024_003C_003E8__locals17.TabViewComponent = new TabViewComponent<UiDynamicTab>(CS_0024_003C_003E8__locals17.GetItem(3));
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(CS_0024_003C_003E8__locals17.CreateTabItem, CS_0024_003C_003E8__locals17.OnTabSelected, CS_0024_003C_003E8__locals17.GetTabData);
					UUIItem item = CS_0024_003C_003E8__locals17.GetItem(0);
					CS_0024_003C_003E8__locals17.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(item, data, CS_0024_003C_003E8__locals17.OnCloseClicked, bAsync: true)
					{
						NeedCaptionSwitchWithToggle = false
					};
					val2 = CS_0024_003C_003E8__locals17.TabComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals17.TabComponent.SetTabRootActive(active: false);
				val2 = CS_0024_003C_003E8__locals17.RewardTabs.RefreshByDataAsync(CS_0024_003C_003E8__locals17.TabDataList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_01b5;
				IL_01b5:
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

	private const int DefaultTabIndex = 0;

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private GenericLayout<DiceGameRewardTabItem, UiDynamicTab>? RewardTabs;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private bool WasInRewardTime;

	private int ActivityId;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		int num = ((OpenParam is int num2) ? num2 : ActivityId);
		if (num != ActivityId)
		{
			ActivityId = num;
			WasInRewardTime = false;
		}
		if (WasInRewardTime)
		{
			DiceGameController.Instance.CheckLimitedRewardTimeOrBackToBattleView(ActivityId);
		}
		WasInRewardTime = DiceGameController.Instance.HasLimitedRewardCountdown(ActivityId);
		OnTabSelected(0);
	}

	protected override void OnTick(float delta)
	{
		if (WasInRewardTime && !IsDestroyOrDestroying && !DiceGameController.Instance.CheckLimitedRewardTimeOrBackToBattleView(ActivityId))
		{
			WasInRewardTime = false;
			RefreshTabRedDots();
		}
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PlayBpCloseAsync();
	}

	protected override UniTask OnPlayingHideSequenceAsync()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PlayBpCloseAsync();
	}

	protected override void OnAfterHide()
	{
		TabViewComponent?.SetCurrentTabViewState(bShow: false);
	}

	protected override void OnBeforeDestroy()
	{
		TabViewComponent?.DestroyTabViewComponent();
		TabViewComponent = null;
		RewardTabs?.ClearChildren();
		RewardTabs = null;
		TabComponent = null;
		TabDataList.Clear();
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private CommonTabItem CreateTabItem(UUIItem? item, int? index)
	{
		return new CommonTabItem();
	}

	private CommonTabData GetTabData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void OnTabSelected(int index)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= TabDataList.Count || ActivityId <= 0 || !IsShowOrShowing)
		{
			return;
		}
		if (TabViewComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "[DiceGameRewardView] 页签内容组件未初始化", new ReadOnlySpan<(string, object)>(("TabIndex", (object)index)));
			return;
		}
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		RewardTabs?.SelectGridProxy(index);
		UiTabViewBase currentTabView = TabViewComponent.GetCurrentTabView();
		if (eUiTabViewName != EUiTabViewName.DiceGameBpRewardView && currentTabView is DiceGameBpRewardView diceGameBpRewardView)
		{
			diceGameBpRewardView.PrepareHideForTabSwitch();
		}
		if (eUiTabViewName != EUiTabViewName.DiceGameTaskRewardView && currentTabView is DiceGameTaskRewardView diceGameTaskRewardView)
		{
			diceGameTaskRewardView.PrepareHideForTabSwitch();
		}
		TabViewComponent.ToggleCallBack(data, eUiTabViewName, null, ActivityId);
		RefreshTabRedDots();
	}

	private void OnCloseClicked()
	{
		CloseMe();
	}

	private UniTask PlayBpCloseAsync()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (TabViewComponent?.GetCurrentTabView() is DiceGameBpRewardView { IsShowOrShowing: not false } diceGameBpRewardView)
		{
			return diceGameBpRewardView.PlayCloseAsync();
		}
		return UniTask.CompletedTask;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId && IsShowOrShowing)
		{
			RefreshTabRedDots();
		}
	}

	private void RefreshTabRedDots()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ActivityModel.Instance.HasClaimableBpTask(ActivityId);
		bool flag2 = ActivityModel.Instance.HasClaimableBpReward(ActivityId);
		for (int i = 0; i < TabDataList.Count; i++)
		{
			UiDynamicTab val = TabDataList[i];
			EUiTabViewName eUiTabViewName = (EUiTabViewName)val.ChildViewName;
			bool redDotState = ((eUiTabViewName == EUiTabViewName.DiceGameTaskRewardView) & flag) || ((eUiTabViewName == EUiTabViewName.DiceGameBpRewardView) & flag2);
			RewardTabs?.GetLayoutItemByIndex(i)?.SetRedDotState(redDotState);
		}
	}
}
