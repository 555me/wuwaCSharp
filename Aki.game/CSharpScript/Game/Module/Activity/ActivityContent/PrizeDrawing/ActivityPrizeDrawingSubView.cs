using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing;

public class ActivityPrizeDrawingSubView : ActivitySubViewBase
{
	private enum EChildType
	{
		PnlLock,
		PnlUnlock,
		TitleItem,
		DescItem,
		TxtProgress,
		PnlProgressGot,
		RewardPreviewComp,
		TipsLock,
		BtnFinish,
		SkipBtn,
		QuestItem,
		PnlProgress
	}

	private enum EState
	{
		Lock,
		Guide,
		Normal,
		Finish
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideSelfAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPrizeDrawingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPrizeDrawingSubView activityPrizeDrawingSubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				}
				if (activityPrizeDrawingSubView.IsGoToMainView)
				{
					activityPrizeDrawingSubView.IsGoToMainView = false;
					UniTask val2 = activityPrizeDrawingSubView.LevelSequencePlayer.PlaySequenceAsync("HideView", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideSelfAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0090;
				}
				goto end_IL_000e;
				IL_0090:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPrizeDrawingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPrizeDrawingSubView activityPrizeDrawingSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = activityPrizeDrawingSubView.GetItem(2);
					activityPrizeDrawingSubView.TitleComponent = new ActivityTitleTypeA();
					list.Add(activityPrizeDrawingSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = activityPrizeDrawingSubView.GetItem(3);
					activityPrizeDrawingSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					list.Add(activityPrizeDrawingSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = activityPrizeDrawingSubView.GetItem(7);
					activityPrizeDrawingSubView.TipsLock = new FunctionalPanelConditionLock();
					list.Add(activityPrizeDrawingSubView.TipsLock.CreateByActorAsync(((UActorComponent)item3).GetOwner()));
					UUIItem item4 = activityPrizeDrawingSubView.GetItem(9);
					activityPrizeDrawingSubView.SkipBtn = new ActivityButtonItem();
					list.Add(activityPrizeDrawingSubView.SkipBtn.CreateByActorAsync(((UActorComponent)item4).GetOwner()));
					UUIItem item5 = activityPrizeDrawingSubView.GetItem(6);
					activityPrizeDrawingSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					list.Add(activityPrizeDrawingSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner()));
					activityPrizeDrawingSubView.QuestItem = new PrizeDrawingQuestItem();
					list.Add(activityPrizeDrawingSubView.QuestItem.CreateThenShowByActorAsync(((UActorComponent)activityPrizeDrawingSubView.GetItem(10)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private FunctionalPanelConditionLock? TipsLock;

	private ActivityButtonItem? SkipBtn;

	private PrizeDrawingQuestItem? QuestItem;

	private bool IsGoToMainView;

	private ActivityPrizeDrawingData ActivityPrizeDrawingData => (ActivityPrizeDrawingData)ActivityBaseData;

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickSkipBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ActivityPrizeDrawingData activityData = ActivityPrizeDrawingData;
		activityData.ReadRedDot();
		TitleComponent.SetActivityBaseData(activityData);
		TitleComponent.SetTitleByText(activityData.GetTitle());
		ActivityDescriptionTypeA? descriptionComponent = DescriptionComponent;
		Activity value = activityData.LocalConfig.Value;
		descriptionComponent.SetContentByTextId(value.Desc);
		string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(activityData.ConditionGroupId);
		if (!string.IsNullOrEmpty(conditionGroupHintText))
		{
			TipsLock.SetTextByTextId(conditionGroupHintText);
		}
		TipsLock.ButtonCallBack = () =>
		{
			ActivityController.Instance.OpenActivityConditionView(activityData.Id);
		};
		SkipBtn.SetFunction(OnClickSkipBtn);
	}

	protected override void OnRefreshView()
	{
		RefreshRewardComponent();
		RefreshPageState();
		RefreshTimerText();
		RefreshProgress();
		RefreshQuest();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideSelfAsync_003Ed__16))]
	protected override UniTask OnBeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideSelfAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideSelfAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPrizeDrawingQuestUpdated, (Action)OnQuestUpdated);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPrizeDrawingQuestUpdated, (Action)OnQuestUpdated);
	}

	private void OnQuestUpdated()
	{
		OnRefreshView();
	}

	private void RefreshProgress()
	{
		ActivityPrizeDrawingData activityPrizeDrawingData = ActivityPrizeDrawingData;
		int currentProgress = activityPrizeDrawingData.GetCurrentProgress();
		int totalProgress = activityPrizeDrawingData.GetTotalProgress();
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText($"{currentProgress}/{totalProgress}", true);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(currentProgress >= totalProgress);
		}
	}

	private void RefreshQuest()
	{
		if (!ActivityPrizeDrawingData.GetPreGuideQuestFinishState())
		{
			PrizeDrawingQuestItem? questItem = QuestItem;
			if (questItem != null)
			{
				questItem.GetRootItem().SetUIActive(false);
			}
			return;
		}
		PrizeDrawingQuestItem? questItem2 = QuestItem;
		if (questItem2 != null)
		{
			questItem2.GetRootItem().SetUIActive(true);
		}
		ActivityPrizeDrawingData activityPrizeDrawingData = ActivityPrizeDrawingData;
		if (activityPrizeDrawingData.IsQuestAllCompleted())
		{
			QuestItem?.RefreshFinishState(isFinished: true);
			return;
		}
		QuestItem?.RefreshFinishState(isFinished: false);
		int? currentQuestId = activityPrizeDrawingData.GetCurrentQuestId();
		if (currentQuestId.HasValue && currentQuestId != 0)
		{
			QuestItem?.RefreshByQuestId(currentQuestId.Value, activityPrizeDrawingData.GetQuestProgress(), activityPrizeDrawingData.GetQuestTotalProgress());
		}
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

	private void RefreshRewardComponent()
	{
		List<TItem> previewReward = ActivityPrizeDrawingData.GetPreviewReward();
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshPageState()
	{
		bool? flag = ActivityBaseData?.IsUnLock();
		if (!flag.HasValue || !flag.Value)
		{
			RefreshByState(EState.Lock);
		}
		else if (!ActivityPrizeDrawingData.GetPreGuideQuestFinishState())
		{
			RefreshByState(EState.Guide);
		}
		else if (ActivityPrizeDrawingData.IsAllFinished())
		{
			RefreshByState(EState.Finish);
		}
		else
		{
			RefreshByState(EState.Normal);
		}
	}

	private void RefreshByState(EState state)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(state == EState.Lock);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(state != EState.Lock);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(state == EState.Normal || state == EState.Finish);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(state == EState.Lock);
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state == EState.Finish);
		}
		UUIItem? item5 = GetItem(9);
		if (item5 != null)
		{
			item5.SetUIActive(state == EState.Guide || state == EState.Normal);
		}
		switch (state)
		{
		case EState.Guide:
			SkipBtn?.SetShowText("Ichiban_Kuji_GuideQuestTips");
			SkipBtn?.SetRedDotVisible(ActivityPrizeDrawingData.NeedFinishGuideQuest());
			break;
		case EState.Normal:
		case EState.Finish:
			EventSystem.Instance.Emit(EEventName.SetActivityViewCurrency, (IReadOnlyList<int>)new List<int> { ActivityPrizeDrawingData.GetCostCoinId() });
			SkipBtn?.SetShowText("Ichiban_Kuji_SkipMainViewTips");
			SkipBtn?.SetRedDotVisible(ActivityPrizeDrawingData.ShouldShowButtonRedDot());
			break;
		case EState.Lock:
			break;
		}
	}

	private void OnClickSkipBtn()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityPrizeDrawingData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityPrizeDrawingData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				IsGoToMainView = true;
				UiManager.Instance.OpenView(EUiViewName.PrizeDrawingMainView);
			}
		});
	}
}
