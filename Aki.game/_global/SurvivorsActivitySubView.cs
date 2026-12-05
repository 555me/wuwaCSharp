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

public class SurvivorsActivitySubView : ActivitySubViewBase
{
	private static class EComponents
	{
		public const int TitleItem = 0;

		public const int DescriptionItem = 1;

		public const int RewardListItem = 2;

		public const int FunctionArea = 3;

		public const int BtnReward = 4;

		public const int TxtReward = 5;

		public const int BtnRewardRedDot = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsActivitySubView survivorsActivitySubView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item2;
				UUIItem item3;
				UUIItem item4;
				switch (num)
				{
				default:
				{
					UUIItem item = survivorsActivitySubView.GetItem(0);
					survivorsActivitySubView.TitleComponent = new ActivityTitleTypeA();
					val2 = survivorsActivitySubView.TitleComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_009f;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0121;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0121:
					val.GetResult();
					item2 = survivorsActivitySubView.GetItem(2);
					survivorsActivitySubView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					val2 = survivorsActivitySubView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01a5;
					IL_009f:
					val.GetResult();
					item3 = survivorsActivitySubView.GetItem(1);
					survivorsActivitySubView.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = survivorsActivitySubView.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0121;
					IL_01a5:
					val.GetResult();
					item4 = survivorsActivitySubView.GetItem(3);
					survivorsActivitySubView.FunctionalComponent = new ActivityFunctionalTypeA(survivorsActivitySubView.ActivityData);
					val2 = survivorsActivitySubView.FunctionalComponent.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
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

	private SurvivorsActivityData ActivityData;

	private ActivityTitleTypeA? TitleComponent;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private ActivityFunctionalTypeA? FunctionalComponent;

	protected override void OnSetData()
	{
		ActivityData = (SurvivorsActivityData)ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action(OnBtnScore)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = ActivityData.LocalConfig;
		if (localConfig.HasValue)
		{
			Activity value = localConfig.Value;
			string descTheme = value.DescTheme;
			bool flag = !StringUtils.IsEmpty(descTheme);
			TitleComponent.SetSubTitleVisible(flag);
			if (flag)
			{
				TitleComponent.SetSubTitleByTextId(descTheme);
			}
			TitleComponent.SetActivityBaseData(ActivityData);
			TitleComponent.SetTitleByText(ActivityData.GetTitle());
			value = localConfig.Value;
			string desc = value.Desc;
			DescriptionComponent.SetContentByTextId(desc);
			List<TItem> previewReward = ActivityData.GetPreviewReward();
			RewardListComponent.SetCommonTitle();
			RewardListComponent.InitGridLayout(RewardListComponent.InitCommonGridItem);
			RewardListComponent.RefreshItemLayout(previewReward);
			FunctionalComponent.FunctionButton.SetFunction(FunctionExecute);
			OnRefreshView();
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (ActivityData.Id == activityId)
		{
			RefreshRewardInfo();
			RefreshRedDot();
		}
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshRedDot();
		RefreshCondition();
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshRedDot()
	{
		GetItem(6).SetUIActive(ActivityData.GetRewardRedDotState());
		FunctionalComponent.SetFunctionRedDotVisible(ActivityData.GetActivityRedDotState());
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

	private void RefreshCondition()
	{
		RefreshRewardInfo();
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnFunction = FunctionExecute
		};
		FunctionalComponent.RefreshGeneralPerformance(parameters);
		bool levelUnlockRedDotState = ActivityData.GetLevelUnlockRedDotState();
		if (levelUnlockRedDotState)
		{
			FunctionalComponent.SetPanelTipByTextId("SurvivorsNewLevelUnlock");
		}
		FunctionalComponent.SetPanelTipVisible(levelUnlockRedDotState);
	}

	private void RefreshRewardInfo()
	{
		int finishedRewardTaskCount = ActivityData.GetFinishedRewardTaskCount();
		int count = ActivityData.RewardTaskMap.Count;
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "SurvivorsReward", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { finishedRewardTaskCount, count }));
	}

	private void OnBtnScore()
	{
		UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueRewardView, null, (bool success, int viewId) =>
		{
			if (success && UiManager.Instance.IsViewShow(EUiViewName.CommonActivityView))
			{
				UiManager.Instance.GetViewByName(EUiViewName.CommonActivityView)?.AddChildViewById(viewId);
			}
		});
	}

	private void FunctionExecute()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityData.SaveCacheState(ESurvivorsActivitySaveFlags.ActivityOpen, 0))
			{
				ActivityData.RefreshActivityRedDot();
			}
			bool? flag = ActivityData?.GetPreGuideQuestFinishState();
			if (!flag.HasValue || !flag.Value)
			{
				int unFinishPreGuideQuestId = ActivityData.GetUnFinishPreGuideQuestId();
				if (unFinishPreGuideQuestId > 0)
				{
					UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
				}
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.SurvivorsRogueMainView);
			}
		});
	}
}
