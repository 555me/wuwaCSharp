using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class ActivitySubViewFeiXuePreheat : ActivitySubViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewFeiXuePreheat _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewFeiXuePreheat activitySubViewFeiXuePreheat = _003C_003E4__this;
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
						goto IL_0157;
					}
					activitySubViewFeiXuePreheat.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					activitySubViewFeiXuePreheat.CommonInfoPanel.SetData(activitySubViewFeiXuePreheat.ActivityBaseData);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { activitySubViewFeiXuePreheat.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)activitySubViewFeiXuePreheat.GetItem(0)).GetOwner()) });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				activitySubViewFeiXuePreheat.RewardBtn = new ButtonItem(activitySubViewFeiXuePreheat.GetItem(1));
				activitySubViewFeiXuePreheat.RewardBtn.SetFunction(activitySubViewFeiXuePreheat.OnRewardBtnClick);
				UUIItem item = activitySubViewFeiXuePreheat.GetItem(2);
				activitySubViewFeiXuePreheat.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
				val2 = activitySubViewFeiXuePreheat.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0157;
				IL_0157:
				val.GetResult();
				activitySubViewFeiXuePreheat.RecommendQuestTipsSubPanel.BindClickBtnTipsCallBack(activitySubViewFeiXuePreheat.OnRecommendBtnClick);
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

	protected ActivitySubViewGeneralInfo? CommonInfoPanel;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	private ButtonItem? RewardBtn;

	protected new ActivityFeiXuePreheatData? ActivityBaseData => base.ActivityBaseData as ActivityFeiXuePreheatData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		CommonInfoPanel?.SetFunctionRedDotVisible(GetFunctionRedDotState());
		RefreshCondition();
		RewardBtn?.SetRedDotVisible(ActivityBaseData.IsExistClaimableTask());
		RewardBtn?.SetText($"{ActivityBaseData.GetFinishedTaskNum()}/{ActivityBaseData.GetTotalTaskNum()}");
		RefreshRecommendQuestTips();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	private bool GetFunctionRedDotState()
	{
		if (!ActivityBaseData.IsFirstDoingTaskIsUnClick())
		{
			return ActivityBaseData.IsExistClaimableTask();
		}
		return true;
	}

	private void RefreshCondition()
	{
		ActivityFunctionalTypeA? functional = CommonInfoPanel.GetFunctional();
		ActivityFunctionAreaParams parameters = new ActivityFunctionAreaParams
		{
			UnlockBtnTextId = "LongShanStage_Join01",
			UnlockBtnFunction = OnConfirmBtnClick
		};
		functional.RefreshGeneralPerformance(parameters);
	}

	private bool IsShowPreOpenTips()
	{
		bool flag = ActivityBaseData.IsUnLock();
		bool flag2 = ActivityBaseData.CanPreOpen();
		return !flag & flag2;
	}

	private void RefreshRecommendQuestTips()
	{
		bool flag = IsShowPreOpenTips();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			RecommendQuestTipsSubPanel.SetTipsTxtByTextId("FeiXueWarmup_1030");
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityBaseData.Id == id)
		{
			CommonInfoPanel?.SetFunctionRedDotVisible(GetFunctionRedDotState());
		}
	}

	private void OnConfirmBtnClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (!ActivityBaseData.GetPreGuideQuestFinishState())
			{
				int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
				UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.FeiXuePreheatMainView, ActivityBaseData);
			}
			EventSystem.Instance.Emit(EEventName.RefreshActivityTab, ActivityBaseData.Id);
		});
	}

	private void OnRewardBtnClick(int _)
	{
		UiManager.Instance.OpenView(EUiViewName.FeiXuePreheatRewardView, ActivityBaseData);
	}

	private void OnRecommendBtnClick()
	{
		if (QuestNewModel.Instance.GetQuest(165800001) == null)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Role_Precondition");
		}
		UiManager.Instance.OpenView(EUiViewName.QuestView, 165800001);
	}
}
