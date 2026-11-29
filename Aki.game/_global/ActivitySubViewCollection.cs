using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySubViewCollection : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int ProgressItem = 2;

		public const int RewardListItem = 3;

		public const int FunctionArea = 4;

		public const int BgView = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewCollection _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewCollection activitySubViewCollection = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				UUIItem item5;
				switch (num)
				{
				default:
				{
					UUIItem item = activitySubViewCollection.GetItem(0);
					activitySubViewCollection.TitleComponent = new ActivityTitleTypeA();
					val2 = activitySubViewCollection.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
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
					goto IL_0125;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a9;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022d;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022d:
					val.GetResult();
					item2 = activitySubViewCollection.GetItem(4);
					activitySubViewCollection.FunctionalComponent = new ActivityFunctionalArea(activitySubViewCollection.ActivityData);
					val2 = activitySubViewCollection.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					item3 = activitySubViewCollection.GetItem(1);
					activitySubViewCollection.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = activitySubViewCollection.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0125;
					IL_01a9:
					val.GetResult();
					item4 = activitySubViewCollection.GetItem(3);
					activitySubViewCollection.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = activitySubViewCollection.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_022d;
					IL_0125:
					val.GetResult();
					item5 = activitySubViewCollection.GetItem(2);
					activitySubViewCollection.ProgressComponent = new ActivityProgressComponents();
					val2 = activitySubViewCollection.ProgressComponent.CreateThenShowByActorAsync(((UActorComponent)item5).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_01a9;
				}
				val.GetResult();
				activitySubViewCollection.LevelSequencePlayer = new LevelSequencePlayer(activitySubViewCollection.GetItem(5));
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

	protected ActivityCollectionData? ActivityData { get; set; }

	private ActivityTitleTypeA? TitleComponent { get; set; }

	private ActivityDescriptionTypeA? DescriptionComponent { get; set; }

	private ActivityProgressComponents? ProgressComponent { get; set; }

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent { get; set; }

	private ActivityFunctionalArea? FunctionalComponent { get; set; }

	private bool IsQuestLockTimeShow { get; set; }

	private long QuestLockTime { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnSetData()
	{
		ActivityData = (ActivityCollectionData)ActivityBaseData;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__35))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TitleComponent.SetActivityBaseData(ActivityData);
		TitleComponent.SetTitleByText(ActivityData.GetTitle());
		DescriptionComponent.SetUiActive(visibility: false);
		RefreshRewardComponent();
		OnRefreshView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityData.Id)
		{
			RefreshRedDot();
		}
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		if (ActivityData.QuestStateMap.TryGetValue(questId, out ICollectionQuestState _))
		{
			RefreshData();
			RefreshProgressComponent();
			NewQuestCheck();
		}
	}

	protected override void OnRefreshView()
	{
		RefreshData();
		RefreshTimerText();
		RefreshProgressComponent();
		RefreshFunctionalComponent();
		RefreshRedDot();
		NewQuestCheck();
	}

	private void NewQuestCheck()
	{
		if (ActivityData.IsHasNewQuestRedDot())
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectionAtivity_NewQuest", (string)null);
			ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshData()
	{
		ActivityData.RefreshRewardData();
	}

	private void RefreshTimerText()
	{
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
		if (IsQuestLockTimeShow)
		{
			ProgressComponent?.SetDescriptionByTextId("CollectionAtivity_AcceptQuestTime", GetRemainQuestUnlockTime(QuestLockTime));
		}
	}

	private void RefreshProgressComponent()
	{
		int item = ActivityData.GetCurrentProgress().Item1;
		int totalProgress = ActivityData.GetTotalProgress();
		int currentProgressQuestId = ActivityData.GetCurrentProgressQuestId();
		IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(currentProgressQuestId);
		string text = ((questConfig != null) ? questConfig.TidName : null);
		string descriptionByText = ((text != null) ? PublicUtil.Instance.GetConfigTextByKey(text) : "");
		ProgressComponent?.SetProgressPercent((float)item / ((float)totalProgress * 1f));
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Text_ItemShow_Text", (string)null);
		ProgressComponent?.SetProgressTextByText(StringUtils.Format(localTextNew, new string[2]
		{
			item.ToString(),
			totalProgress.ToString()
		}));
		ProgressComponent?.SetTitleByTextId("CollectActivity_schedule");
		switch (ActivityData.GetProgressState())
		{
		case ECollectionState.PreQuest:
		{
			string preShowGuideQuestName = ActivityData.GetPreShowGuideQuestName();
			ProgressComponent?.SetDescriptionByText(preShowGuideQuestName);
			break;
		}
		case ECollectionState.InQuest:
		{
			ActivityData.QuestStateMap.TryGetValue(currentProgressQuestId, out ICollectionQuestState value);
			if (value != null)
			{
				bool flag = (double)value.QuestUnlockStamp - TimeUtil.Instance.GetServerTime() < 0.0;
				if ((value.QuestState == 2) | flag)
				{
					ProgressComponent?.SetDescriptionByText(descriptionByText);
					IsQuestLockTimeShow = false;
					break;
				}
				QuestLockTime = value.QuestUnlockStamp;
				ProgressComponent?.SetDescriptionByTextId("CollectionAtivity_AcceptQuestTime", GetRemainQuestUnlockTime(QuestLockTime));
				IsQuestLockTimeShow = true;
			}
			break;
		}
		case ECollectionState.Finished:
			ProgressComponent?.SetDescriptionByTextId("CollectActivity_state_finish");
			break;
		}
	}

	private string GetRemainQuestUnlockTime(long endTime)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)endTime - serverTime, TimeUtil.Instance.Minute);
		(ETimeType, ETimeType) questLockTimeTypeData = GetQuestLockTimeTypeData(num);
		ICountDown countDownDataFormat = TimeUtil.Instance.GetCountDownDataFormat2(num, questLockTimeTypeData.Item1, questLockTimeTypeData.Item2);
		return ((countDownDataFormat != null) ? countDownDataFormat.CountDownText : null) ?? "";
	}

	private (ETimeType, ETimeType) GetQuestLockTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return ((ETimeType)3, (ETimeType)2);
		}
		if (remainTime > 3600.0)
		{
			return ((ETimeType)2, (ETimeType)2);
		}
		return ((ETimeType)1, (ETimeType)1);
	}

	private void RefreshRewardComponent()
	{
		List<TItem> previewReward = ActivityData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("CollectActivity_reward");
		RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshFunctionalComponent()
	{
		bool flag = ActivityData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityData.ConditionGroupId, ActivityData.Id);
		}
		FunctionalComponent.SetRewardButtonVisible(flag);
		if (flag)
		{
			FunctionalComponent.SetRewardButtonFunction(OpenRewardPopUp);
		}
		FunctionalComponent.FunctionButton.SetUiActive(flag);
		if (flag)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_Button_ahead", (string)null);
			FunctionalComponent.FunctionButton.SetText(localTextNew);
			FunctionalComponent.FunctionButton.SetFunction(JumpFunction);
		}
	}

	private void RefreshRedDot()
	{
		bool rewardRedDotVisible = ActivityData.IsHasRewardRedPoint();
		FunctionalComponent.SetRewardRedDotVisible(rewardRedDotVisible);
		bool redDotVisible = ActivityData.IsHasNewQuestRedDot();
		FunctionalComponent.FunctionButton.SetRedDotVisible(redDotVisible);
	}

	public override void PlaySubViewSequence(string name, bool blockClick = false)
	{
		RefreshBg();
	}

	private void RefreshBg()
	{
		int item = ActivityData.GetCurrentProgress().Item1;
		string text = $"Shape0{item}";
		if (LevelSequencePlayer.GetCurrentSequence() == text)
		{
			LevelSequencePlayer.ReplaySequenceByKey(text);
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName(text);
		}
	}

	private void OpenRewardPopUp()
	{
		IActivityRewardViewData allRewardQuestDataList = ActivityData.GetAllRewardQuestDataList();
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, allRewardQuestDataList);
	}

	private void JumpFunction()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			switch (ActivityData.GetProgressState())
			{
			case ECollectionState.PreQuest:
			{
				int preGuideQuestId = ActivityData.GetUnFinishPreGuideQuestId();
				if (!QuestNewModel.Instance.IsTrackingQuest(preGuideQuestId))
				{
					QuestNewController.Instance.RequestTrackQuest(preGuideQuestId, bTrack: true, ERequestTrackOperate.Auto, ESetTrackReason.None, JumpToQuest);
				}
				else
				{
					JumpToQuest();
				}
				break;
			}
			case ECollectionState.InQuest:
			{
				int item = ActivityData.GetCurrentProgress().Item1;
				GatherActivity activityCollectionConfig = ActivityCollectionConfig.Instance.GetActivityCollectionConfig(item + 1);
				WorldMapViewOpenParams data = new WorldMapViewOpenParams
				{
					MarkId = activityCollectionConfig.MarkId,
					MarkType = EMarkType.None,
					OpenFogId = 0
				};
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
				int currentProgressQuestId = ActivityData.GetCurrentProgressQuestId();
				ActivityModel.Instance.SaveActivityData(ActivityData.Id, currentProgressQuestId, 0, 0, 0);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
				break;
			}
			case ECollectionState.Finished:
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("CollectActivity_prompt_finish", (string)null);
				ScrollingTipsController.Instance.ShowTipsByText(localTextNew);
				break;
			}
			}
		});
	}
}
