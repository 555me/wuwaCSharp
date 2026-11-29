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

public class DangoAbyssSubView : ActivitySubViewBase
{
	private class EComponent
	{
		public const int TitleItem = 0;

		public const int DescItem = 1;

		public const int RewardItem = 2;

		public const int FunctionalAreaItem = 3;

		public const int LimitRewardBtn = 4;

		public const int LimitRewardProgress = 5;

		public const int RewardBtn = 6;

		public const int RewardProgress = 7;

		public const int LimitRewardBtnItem = 8;

		public const int RewardBtnItem = 9;

		public const int SpineActor = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssSubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssSubView dangoAbyssSubView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					dangoAbyssSubView.TitleComponent = new ActivityTitleTypeA();
					list.Add(dangoAbyssSubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssSubView.GetItem(0)).GetOwner()));
					dangoAbyssSubView.DescriptionComponent = new ActivityDescriptionTypeA();
					list.Add(dangoAbyssSubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssSubView.GetItem(1)).GetOwner()));
					dangoAbyssSubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					list.Add(dangoAbyssSubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssSubView.GetItem(2)).GetOwner()));
					dangoAbyssSubView.FunctionalComponent = new ActivityFunctionalTypeA(dangoAbyssSubView.ActivityBaseData);
					list.Add(dangoAbyssSubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssSubView.GetItem(3)).GetOwner()));
					dangoAbyssSubView.LimitRewardBtn = new ActivityButtonItem();
					list.Add(dangoAbyssSubView.LimitRewardBtn.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssSubView.GetItem(8)).GetOwner()));
					dangoAbyssSubView.LimitRewardBtn.SetFunction(() =>
					{
						DangoAbyssController.Instance.OpenAbyssLimitRewardView(needScene: false);
					});
					dangoAbyssSubView.RewardBtn = new ActivityButtonItem();
					list.Add(dangoAbyssSubView.RewardBtn.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssSubView.GetItem(9)).GetOwner()));
					dangoAbyssSubView.RewardBtn.SetFunction(() =>
					{
						DangoAbyssController.Instance.OpenAbyssRewardView(needScene: false);
					});
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				dangoAbyssSubView.FunctionalComponent.SetRewardButtonVisible(bVisible: false);
				dangoAbyssSubView.FunctionalComponent.FunctionButton.SetFunction(dangoAbyssSubView.FunctionExecute);
				dangoAbyssSubView.RewardListComponent.InitGridLayout(dangoAbyssSubView.RewardListComponent.InitCommonGridItem);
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

	private DangoAbyssActivityData? DangoAbyssActivityData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	private ActivityButtonItem? LimitRewardBtn;

	private ActivityButtonItem? RewardBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(USpineSkeletonAnimationComponent))
		};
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
		DangoAbyssActivityData = ActivityBaseData as DangoAbyssActivityData;
	}

	protected override void OnBeforeShow()
	{
		BindRedDot();
		GetSpine(10).SetAnimation(0, "start", false).AnimationComplete.Add((Action<UTrackEntry>)((UTrackEntry? _) =>
		{
			GetSpine(10).SetAnimation(0, "idle", true);
		}));
	}

	protected override void OnBeforeHide()
	{
		RemoveRedDot();
		GetSpine(10).ClearTracks();
	}

	private void BindRedDot()
	{
		LimitRewardBtn?.BindRedDot(ERedDotName.RedDotDangoLimitReward, ActivityBaseData.Id);
		RewardBtn?.BindRedDot(ERedDotName.RedDotDangoCommonReward, ActivityBaseData.Id);
	}

	private void RemoveRedDot()
	{
		LimitRewardBtn?.UnBindGivenUid(ActivityBaseData.Id);
		RewardBtn?.UnBindGivenUid(ActivityBaseData.Id);
	}

	protected override void OnRefreshView()
	{
		Nullable localConfig = ActivityBaseData.LocalConfig;
		if (localConfig.HasValue)
		{
			RefreshDesc();
			RefreshTitle();
			RefreshReward();
			RefreshFunctionalComponent();
			RefreshState();
			RefreshProgressText();
		}
	}

	private void RefreshProgressText()
	{
		bool flag = DangoAbyssActivityData.CheckInLimitTime();
		LimitRewardBtn?.SetActive(flag);
		if (flag)
		{
			string remainTimeText = DangoAbyssActivityData.GetRemainTimeText();
			LimitRewardBtn?.SetText(remainTimeText);
		}
		string rewardFinishProgressText = DangoAbyssActivityData.GetRewardFinishProgressText();
		RewardBtn.SetText(rewardFinishProgressText);
	}

	private void RefreshDesc()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Activity value = ActivityBaseData.LocalConfig.Value;
		string descTheme = value.DescTheme;
		string desc = value.Desc;
		bool flag = !StringUtils.IsEmpty(descTheme);
		TitleComponent.SetSubTitleVisible(flag);
		if (flag)
		{
			TitleComponent.SetSubTitleByTextId(descTheme);
		}
		DescriptionComponent.SetContentByTextId(desc);
		string descThemeIcon = value.DescThemeIcon;
		if (!string.IsNullOrEmpty(descThemeIcon))
		{
			TitleComponent?.SetSubTitleIconByPath(descThemeIcon);
		}
	}

	private void RefreshTitle()
	{
		TitleComponent.SetActivityBaseData(ActivityBaseData);
		TitleComponent.SetTitleByText(ActivityBaseData.GetTitle());
		var (flag, timeTextByText, _) = GetTimeVisibleAndRemainTime();
		TitleComponent.SetTimeTextVisible(flag);
		if (flag)
		{
			TitleComponent.SetTimeTextByText(timeTextByText);
		}
		TitleComponent.SetActivityBaseData(ActivityBaseData);
	}

	private void RefreshReward()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardListComponent.SetTitleByTextId("BossRushCollectReward");
		RewardListComponent.RefreshItemLayout(previewReward);
	}

	private void RefreshState()
	{
		bool flag = ActivityBaseData.IsUnLock();
		FunctionalComponent.SetPanelConditionVisible(!flag);
		if (!flag)
		{
			FunctionalComponent.SetPerformanceConditionLock(ActivityBaseData.ConditionGroupId, ActivityBaseData.Id);
		}
		FunctionalComponent.FunctionButton.SetUiActive(flag);
	}

	private void RefreshFunctionalComponent()
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("DangoAbyssEnterText", (string)null);
		FunctionalComponent.FunctionButton.SetText(localTextNew);
		bool redDotVisible = ActivityBaseData.IsUnLock() && DangoAbyssModel.Instance.GetAbyssDangoEnterNew();
		FunctionalComponent.FunctionButton.SetRedDotVisible(redDotVisible);
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			DangoAbyssModel.Instance.SetAbyssDangoEnterNew(ifNew: false);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityBaseData.Id);
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				DangoAbyssController.Instance.OpenCurrentActivityAbyssEntrance();
			}
		});
	}

	protected override void OnTimer(float gap)
	{
		base.OnTimer(gap);
		RefreshTitle();
	}
}
