using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class ActivityFishingSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardListItem = 2;

		public const int FunctionArea = 3;

		public const int LimitTimeReward = 4;

		public const int PermanentReward = 5;

		public const int RecommendQuestItem = 6;

		public const int MaleItem = 7;

		public const int FemaleItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideSelfAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFishingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFishingSubView activityFishingSubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					activityFishingSubView.LimitTimeRewardItem.SetActive(visibility: false);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideSelfAsync_003Ed__16>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityFishingSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityFishingSubView activityFishingSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = activityFishingSubView.GetItem(0);
					activityFishingSubView.TitleComponent = new ActivityTitleTypeA();
					list.Add(activityFishingSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					UUIItem item2 = activityFishingSubView.GetItem(1);
					activityFishingSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					list.Add(activityFishingSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = activityFishingSubView.GetItem(2);
					activityFishingSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					list.Add(activityFishingSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					UUIItem item4 = activityFishingSubView.GetItem(3);
					activityFishingSubView.FunctionalComponent = new ActivityFunctionalTypeA(activityFishingSubView.ActivityBaseData);
					list.Add(activityFishingSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()));
					UUIItem item5 = activityFishingSubView.GetItem(4);
					activityFishingSubView.LimitTimeRewardItem = new FishingRewardLimitTimeButton(activityFishingSubView.ActivityBaseData);
					list.Add(activityFishingSubView.LimitTimeRewardItem.CreateByActorAsync(((UActorComponent)item5).GetOwner()));
					UUIItem item6 = activityFishingSubView.GetItem(5);
					activityFishingSubView.PermanentRewardItem = new FishingPermanentRewardButton();
					list.Add(activityFishingSubView.PermanentRewardItem.CreateByActorAsync(((UActorComponent)item6).GetOwner()));
					UUIItem item7 = activityFishingSubView.GetItem(6);
					activityFishingSubView.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
					list.Add(activityFishingSubView.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)item7).GetOwner()));
					activityFishingSubView.RecommendQuestTipsSubPanel.BindClickBtnTipsCallBack(activityFishingSubView.OnRecommendBtnClick);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private ActivityTitleTypeA TitleComponent;

	private ActivityDescriptionTypeA DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem> RewardListComponent;

	private ActivityFunctionalTypeA FunctionalComponent;

	private FishingRewardLimitTimeButton LimitTimeRewardItem;

	private FishingPermanentRewardButton PermanentRewardItem;

	private RecommendQuestTipsSubPanel RecommendQuestTipsSubPanel;

	protected new ActivityFishingData? ActivityBaseData => base.ActivityBaseData as ActivityFishingData;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityBaseData.LocalConfig;
		Activity value = localConfig.Value;
		string descTheme = value.DescTheme;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		value = localConfig.Value;
		string desc = value.Desc;
		DescriptionComponent.SetContentByTextId(desc);
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("CollectActivity_reward");
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
		RefreshButton();
		FunctionalComponent.FunctionButton.SetExtraFunction(ExtraButtonFunction);
		SwitchGenderItem();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivityPreOpen, (Delegate)new Action<int>(OnActivityPreOpen));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivityPreOpen, (Delegate)new Action<int>(OnActivityPreOpen));
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshCondition();
		RefreshRedDot();
		RefreshRecommendQuestTips();
		RefreshButton();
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

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void SwitchGenderItem()
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}

	private void RefreshCondition()
	{
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "Fishing_Goto",
			UnlockBtnFunction = FunctionExecute,
			BeforePreOpenCheck = BeforeFunctionCheck
		};
		FunctionalComponent.RefreshGeneralPerformance(parameters);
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

	private void RefreshButton()
	{
		LimitTimeRewardItem.RefreshActive();
		bool flag = ActivityBaseData.IsUnLock();
		if (flag)
		{
			PermanentRewardItem.Refresh();
		}
		PermanentRewardItem.SetUiActive(flag);
	}

	private void RefreshRedDot()
	{
		bool buttonRedPointShowState = ActivityBaseData.GetButtonRedPointShowState();
		FunctionalComponent.SetFunctionRedDotVisible(buttonRedPointShowState);
	}

	private void OnRecommendBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DirectTrainRecommendQuest);
		Action value = () =>
		{
			int? recommendQuestLinkId = ActivityBaseData.GetRecommendQuestLinkId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, recommendQuestLinkId);
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private bool IsShowRecommend()
	{
		return !ActivityBaseData.IsRecommendQuestFinished();
	}

	private void RefreshRecommendQuestTips()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsShowRecommend();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			FishingActivity activityConfig = ActivityBaseData.GetActivityConfig();
			string recommendQuestLabel = activityConfig.RecommendQuestLabel;
			RecommendQuestTipsSubPanel.SetTipsTxtByTextId(recommendQuestLabel);
		}
	}

	private void ExtraButtonFunction()
	{
		if (!ActivityBaseData.SaveFirstCheckRedDotState(EFishingActivityCheckSaveFlag.PreOpen))
		{
			RefreshRedDot();
		}
	}

	private void OnActivityPreOpen(int activityId)
	{
		if (ActivityBaseData.Id == activityId)
		{
			int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
			if (!QuestNewModel.Instance.IsTrackingQuest(unFinishPreGuideQuestId))
			{
				QuestNewController.Instance.RequestTrackQuest(unFinishPreGuideQuestId, bTrack: true, ERequestTrackOperate.Auto);
			}
		}
	}

	private bool BeforeFunctionCheck()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("CantUseInMultiplayerMode");
			return false;
		}
		return true;
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			ActivityController.Instance.OpenActivityContentView(ActivityBaseData);
		});
	}
}
