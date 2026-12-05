using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

public class LinkageRewardActivitySubView : ActivitySubViewBase
{
	private static class EComponents
	{
		public const int TitleItem = 0;

		public const int RewardItemA1 = 1;

		public const int RewardItemA2 = 2;

		public const int RewardItemA3 = 3;

		public const int Progress = 4;

		public const int Content = 5;

		public const int RewardItemB = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowSelfAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkageRewardActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkageRewardActivitySubView linkageRewardActivitySubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					linkageRewardActivitySubView.HasAutoScrolledRewardItemB = false;
					linkageRewardActivitySubView.PendingFocusRewardIndex = -1;
					linkageRewardActivitySubView.PendingFocusRequestId = 0;
					linkageRewardActivitySubView.CanApplyGamepadFocus = true;
					linkageRewardActivitySubView.RefreshRewardLayout(playGridAnimForListB: true);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowSelfAsync_003Ed__23>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LinkageRewardActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LinkageRewardActivitySubView linkageRewardActivitySubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIHorizontalLayout horizontalLayout;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				UUIItem item6;
				switch (num)
				{
				default:
				{
					UUIItem item = linkageRewardActivitySubView.GetItem(0);
					linkageRewardActivitySubView.TitleComponent = new LinkageRewardActivityTitle();
					val2 = linkageRewardActivitySubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0227;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0227:
					val.GetResult();
					item2 = linkageRewardActivitySubView.GetItem(6);
					horizontalLayout = linkageRewardActivitySubView.GetHorizontalLayout(5);
					if (horizontalLayout != null && ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null) != null)
					{
						Func<LinkageRewardRewardItem> gridProxyCreateFunction = linkageRewardActivitySubView.InitRewardItemB;
						AActor owner = ((UActorComponent)item2).GetOwner();
						linkageRewardActivitySubView.RewardItemBLayout = new GenericLayout<LinkageRewardRewardItem, TimePointRewardData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
						linkageRewardActivitySubView.CacheRewardItemBScrollView(horizontalLayout);
					}
					item3 = linkageRewardActivitySubView.GetItem(4);
					linkageRewardActivitySubView.ProgressPanel = new LinkageRewardProgressPanel();
					val2 = linkageRewardActivitySubView.ProgressPanel.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					item4 = linkageRewardActivitySubView.GetItem(1);
					linkageRewardActivitySubView.RewardItemA1 = new LinkageRewardRewardItemA();
					val2 = linkageRewardActivitySubView.RewardItemA1.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0123;
					IL_01a5:
					val.GetResult();
					item5 = linkageRewardActivitySubView.GetItem(3);
					linkageRewardActivitySubView.RewardItemA3 = new LinkageRewardRewardItemA();
					val2 = linkageRewardActivitySubView.RewardItemA3.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0227;
					IL_0123:
					val.GetResult();
					item6 = linkageRewardActivitySubView.GetItem(2);
					linkageRewardActivitySubView.RewardItemA2 = new LinkageRewardRewardItemA();
					val2 = linkageRewardActivitySubView.RewardItemA2.CreateThenShowByActorAsync(((UActorComponent)item6).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01a5;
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

	private const int FocusRetryMaxCount = 600;

	private LinkageRewardActivityData? LinkageRewardData;

	private LinkageRewardActivityTitle? TitleComponent;

	private LinkageRewardRewardItemA? RewardItemA1;

	private LinkageRewardRewardItemA? RewardItemA2;

	private LinkageRewardRewardItemA? RewardItemA3;

	private GenericLayout<LinkageRewardRewardItem, TimePointRewardData>? RewardItemBLayout;

	private UUIScrollViewWithScrollbarComponent? RewardItemBScrollView;

	private LinkageRewardProgressPanel? ProgressPanel;

	private bool HasAutoScrolledRewardItemB;

	private int AutoScrollRewardItemBRequestId;

	private bool HasPendingRefreshRewardLayout;

	private int PendingFocusRewardIndex = -1;

	private int PendingFocusRequestId;

	private bool CanApplyGamepadFocus = true;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		LinkageRewardData = ActivityBaseData as LinkageRewardActivityData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RewardItemA1.OnClickToGet = OnGetReward;
		RewardItemA2.OnClickToGet = OnGetReward;
		RewardItemA3.OnClickToGet = OnGetReward;
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		TitleComponent.SetSubTitleVisible(bVisible: false);
		TitleComponent.SetSubTitleIconVisible(bVisible: false);
		TitleComponent.ApplyLinkageSubTitleVisible(bVisible: false);
	}

	protected override void OnRefreshView()
	{
		EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityBaseData.Id);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowSelfAsync_003Ed__23))]
	protected override UniTask OnBeforeShowSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowSelfAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowSelfAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetActive(bool visibility)
	{
		if (!visibility)
		{
			PendingFocusRequestId++;
		}
		base.SetActive(visibility);
	}

	public override void OnCommonViewStateChange(bool show)
	{
		CanApplyGamepadFocus = !show;
		if (CanApplyGamepadFocus && PendingFocusRewardIndex >= 0)
		{
			ScheduleApplyPendingFocus(LinkageRewardData.GetRewardDataList().Count);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityBaseData.Id == id)
		{
			ScheduleRefreshRewardLayout();
		}
	}

	private void ScheduleRefreshRewardLayout()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (!HasPendingRefreshRewardLayout)
		{
			HasPendingRefreshRewardLayout = true;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				HasPendingRefreshRewardLayout = false;
				RefreshRewardLayout();
			}), (Stat)null, (string)null);
		}
	}

	private void RefreshRewardLayout(bool playGridAnimForListB = false)
	{
		List<TimePointRewardData> keepRewardDataList = LinkageRewardData.GetKeepRewardDataList();
		List<TimePointRewardData> normalRewardList = LinkageRewardData.GetRewardDataList();
		RefreshKeepRewardPanel(RewardItemA1, (keepRewardDataList.Count > 0) ? keepRewardDataList[0] : null, 0);
		RefreshKeepRewardPanel(RewardItemA2, (keepRewardDataList.Count > 1) ? keepRewardDataList[1] : null, 1);
		RefreshKeepRewardPanel(RewardItemA3, (keepRewardDataList.Count > 2) ? keepRewardDataList[2] : null, 2);
		int requestId = ++AutoScrollRewardItemBRequestId;
		RewardItemBLayout?.RefreshByData(normalRewardList, () =>
		{
			if (requestId == AutoScrollRewardItemBRequestId)
			{
				int num = FindPreferredRewardIndex(normalRewardList);
				PendingFocusRewardIndex = num;
				TryAutoScrollRewardItemB(num);
				ScheduleApplyPendingFocus(normalRewardList.Count);
			}
		}, playGridAnimForListB);
		ProgressPanel?.Refresh(keepRewardDataList, LinkageRewardData.GetCurrentCheckInDay());
	}

	private void CacheRewardItemBScrollView(UUIHorizontalLayout contentLayout)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)contentLayout).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		UActorComponent obj2 = ((obj != null) ? obj.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewWithScrollbarComponent.StaticClass())) : null);
		UUIScrollViewWithScrollbarComponent val = (UUIScrollViewWithScrollbarComponent)(object)((obj2 is UUIScrollViewWithScrollbarComponent) ? obj2 : null);
		if (val != null)
		{
			RewardItemBScrollView = val;
			return;
		}
		UUIItem val2 = ((ULGUIBehaviour)contentLayout).RootUIComp.Get();
		for (UUIItem val3 = ((val2 != null) ? val2.GetParentAsUIItem() : null); val3 != null; val3 = val3.GetParentAsUIItem())
		{
			AActor owner2 = ((UActorComponent)val3).GetOwner();
			AActor obj3 = ((owner2 is AUIBaseActor) ? owner2 : null);
			UActorComponent obj4 = ((obj3 != null) ? obj3.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIScrollViewWithScrollbarComponent.StaticClass())) : null);
			UUIScrollViewWithScrollbarComponent val4 = (UUIScrollViewWithScrollbarComponent)(object)((obj4 is UUIScrollViewWithScrollbarComponent) ? obj4 : null);
			if (val4 != null)
			{
				RewardItemBScrollView = val4;
				break;
			}
		}
	}

	private void TryAutoScrollRewardItemB(int targetIndex)
	{
		if (HasAutoScrolledRewardItemB || targetIndex < 0)
		{
			return;
		}
		HasAutoScrolledRewardItemB = true;
		UUIScrollViewWithScrollbarComponent rewardItemBScrollView = RewardItemBScrollView;
		if (rewardItemBScrollView != null && ((UnrealObject)rewardItemBScrollView).IsValid())
		{
			UUIItem val = RewardItemBLayout?.GetItemByIndex(targetIndex);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				rewardItemBScrollView.ScrollToLeftLater(val, false);
			}
		}
	}

	private LinkageRewardRewardItem InitRewardItemB()
	{
		return new LinkageRewardRewardItem
		{
			OnClickToGet = OnGetReward
		};
	}

	private int FindPreferredRewardIndex(List<TimePointRewardData> normalRewardList)
	{
		for (int i = 0; i < normalRewardList.Count; i++)
		{
			if (normalRewardList[i].RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				return i;
			}
		}
		int num = normalRewardList.FindIndex((TimePointRewardData data) => data.RewardState == ETimePointRewardState.Lock);
		if (num >= 0)
		{
			return num;
		}
		for (int num2 = normalRewardList.Count - 1; num2 >= 0; num2--)
		{
			if (normalRewardList[num2].RewardState == ETimePointRewardState.UnlockAndClaimed)
			{
				return num2;
			}
		}
		return 0;
	}

	private bool TryAlignGamepadEntryFocus(int targetIndex, int totalCount)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsInGamepad() || totalCount <= 0 || targetIndex < 0)
		{
			return false;
		}
		if (!CanApplyGamepadFocus)
		{
			return false;
		}
		UUIItem val = FindFocusTargetRewardItem(targetIndex, totalCount);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		AActor owner = ((UActorComponent)val).GetOwner();
		if (!(((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener))
		{
			return false;
		}
		UUIItem val2 = RewardItemBLayout?.GetItemByIndex(targetIndex);
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			UUIScrollViewWithScrollbarComponent? rewardItemBScrollView = RewardItemBScrollView;
			if (rewardItemBScrollView != null)
			{
				rewardItemBScrollView.ScrollToLeftLater(val2, false);
			}
		}
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2 = UiNavigationNewController.Instance?.GetCurrentNavigationFocusListener();
		if (tsUiNavigationBehaviorListener2 != null && tsUiNavigationBehaviorListener2.GroupName != tsUiNavigationBehaviorListener.GroupName)
		{
			return false;
		}
		UiNavigationNewController.Instance?.SetNavigationFocusForView(val, checkDirty: true);
		return true;
	}

	private void ScheduleApplyPendingFocus(int totalCount)
	{
		if (Info.Instance.IsInGamepad() && totalCount > 0 && CanApplyGamepadFocus)
		{
			TryApplyPendingFocusWithRetry(++PendingFocusRequestId, totalCount, 600);
		}
	}

	private void TryApplyPendingFocusWithRetry(int requestId, int totalCount, int remainRetryCount)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (requestId == PendingFocusRequestId && IsUiActiveInHierarchy() && !TryAlignGamepadEntryFocus(PendingFocusRewardIndex, totalCount) && remainRetryCount > 0 && IsUiActiveInHierarchy())
			{
				TryApplyPendingFocusWithRetry(requestId, totalCount, remainRetryCount - 1);
			}
		}), (Stat)null, (string)null);
	}

	private UUIItem? FindFocusTargetRewardItem(int index, int totalCount)
	{
		UUIItem val = (RewardItemBLayout?.GetLayoutItemByIndex(index))?.GetNavigationFocusItem();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		return val;
	}

	private void RefreshKeepRewardPanel(LinkageRewardRewardItemA? panel, TimePointRewardData? data, int gridIndex)
	{
		if (panel != null)
		{
			if (data == null)
			{
				panel.SetUiActive(visibility: false);
				return;
			}
			panel.SetUiActive(visibility: true);
			bool hasConnector = gridIndex > 0;
			panel.RefreshWithNextState(data, isSelected: false, gridIndex, hasConnector);
		}
	}

	private void OnGetReward(int id, int gridIndex, bool isKeepReward)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LinkageCheckInType fallbackType = (LinkageCheckInType)(isKeepReward ? 1 : 0);
		LinkageRewardActivityController.ClaimAllRewardsByController(LinkageRewardData.Id, id, fallbackType, () =>
		{
			RefreshRewardLayout();
		});
	}
}
