using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballActivitySubView : ActivitySubViewBase
{
	private enum EComponents
	{
		CommonActionInfo,
		LimitRewardButton,
		RewardButton,
		TexPlanetBehind,
		TexPlanetMiddle,
		TexPlanetFront,
		QuestTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballActivitySubView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballActivitySubView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals20.CommonInfoPanel = new ActivitySubViewGeneralInfo();
					CS_0024_003C_003E8__locals20.CommonInfoPanel.SetData(CS_0024_003C_003E8__locals20.ActivityBaseData);
					List<UniTask> list = new List<UniTask> { CS_0024_003C_003E8__locals20.CommonInfoPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(0)).GetOwner()) };
					UUIItem item = CS_0024_003C_003E8__locals20.GetItem(6);
					if (item != null)
					{
						CS_0024_003C_003E8__locals20.RecommendQuestTipsSubPanel = new RecommendQuestTipsSubPanel();
						list.Add(CS_0024_003C_003E8__locals20.RecommendQuestTipsSubPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					}
					UniTask val = UniTask.WhenAll(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals20.RecommendQuestTipsSubPanel?.BindClickBtnTipsCallBack(CS_0024_003C_003E8__locals20.OnRecommendTaskBtnClick);
				CS_0024_003C_003E8__locals20.TimeLimitRewardButton = new ButtonItem(CS_0024_003C_003E8__locals20.GetItem(1));
				CS_0024_003C_003E8__locals20.TimeLimitRewardButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals20.OnTimeLimitRewardButtonClick();
				});
				CS_0024_003C_003E8__locals20.TimeLimitRewardButton.SetButtonAllowEventBubbleUp(value: true);
				CS_0024_003C_003E8__locals20.PermanentRewardButton = new ButtonItem(CS_0024_003C_003E8__locals20.GetItem(2));
				CS_0024_003C_003E8__locals20.PermanentRewardButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals20.OnPermanentRewardButtonClick();
				});
				CS_0024_003C_003E8__locals20.PermanentRewardButton.SetButtonAllowEventBubbleUp(value: true);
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

	private ButtonItem? TimeLimitRewardButton;

	private ButtonItem? PermanentRewardButton;

	private RecommendQuestTipsSubPanel? RecommendQuestTipsSubPanel;

	protected new PinballActivityData? ActivityBaseData => base.ActivityBaseData as PinballActivityData;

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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChangeHandler);
		EventSystem.Instance.Add<int>(EEventName.OnQuestRedDotStateChange, OnQuestRedDotStateChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChangeHandler));
		EventSystem.Instance.Remove<int>(EEventName.OnQuestRedDotStateChange, OnQuestRedDotStateChange);
	}

	private void OnQuestStateChangeHandler(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		OnQuestStateChange(questId);
	}

	private bool IsPinballRelatedQuest(int questId)
	{
		PinballActivityData activityBaseData = ActivityBaseData;
		if (activityBaseData == null)
		{
			return false;
		}
		if (activityBaseData.GetRecommendTaskId() == questId)
		{
			return true;
		}
		List<int> preGuideQuestIds = activityBaseData.GetPreGuideQuestIds();
		if (preGuideQuestIds != null)
		{
			foreach (int item in preGuideQuestIds)
			{
				if (item == questId)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnQuestStateChange(int questId)
	{
		if (IsPinballRelatedQuest(questId))
		{
			RefreshView();
		}
	}

	private void OnQuestRedDotStateChange(int questId)
	{
		if (questId == 0 || IsPinballRelatedQuest(questId))
		{
			RefreshRedDot();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == ActivityBaseData?.Id)
		{
			RefreshRewardButtons();
		}
	}

	protected override void OnRefreshView()
	{
		CommonInfoPanel?.OnRefreshView();
		RefreshCondition();
		RefreshRewardButtons();
		RefreshRecommendTaskTips();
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
		functional?.FunctionButton?.SetButtonAllowEventBubbleUp(value: true);
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimeLimitRewardButtonText();
	}

	private void RefreshRewardButtons()
	{
		RefreshTimeLimitRewardButtonText();
		RefreshPermanentRewardButtonText();
		RefreshRedDot();
	}

	private void RefreshTimeLimitRewardButtonText()
	{
		bool flag = ActivityBaseData.CheckIfInRewardTime();
		TimeLimitRewardButton?.SetUiActive(flag);
		if (flag)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("Pinball_Main_LimitedRewardTime", (string)null);
			if (localTextNew != null)
			{
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityBaseData.EndRewardTime, localTextNew);
				TimeLimitRewardButton?.SetText(remainTimeText ?? "");
			}
		}
	}

	private void RefreshPermanentRewardButtonText()
	{
		var (value, value2) = ActivityBaseData.GetPermanentTaskProgress();
		PermanentRewardButton?.SetText($"{value}/{value2}");
	}

	private void RefreshRedDot()
	{
		PinballActivityData activityBaseData = ActivityBaseData;
		bool redDotVisible = false;
		if (activityBaseData.CheckIfInRewardTime())
		{
			foreach (PinballTaskData timeLimitTask in activityBaseData.GetTimeLimitTaskList())
			{
				if (timeLimitTask.IsUnclaimed)
				{
					redDotVisible = true;
					break;
				}
			}
		}
		bool redDotVisible2 = false;
		foreach (PinballTaskData permanentTask in activityBaseData.GetPermanentTaskList())
		{
			if (permanentTask.IsUnclaimed)
			{
				redDotVisible2 = true;
				break;
			}
		}
		TimeLimitRewardButton?.SetRedDotVisible(redDotVisible);
		PermanentRewardButton?.SetRedDotVisible(redDotVisible2);
		CommonInfoPanel?.SetFunctionRedDotVisible(activityBaseData.IsMainHubEntranceHasRedDot());
	}

	private void OnConfirmBtnClick()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			if (ActivityBaseData != null)
			{
				if (!ActivityBaseData.GetPreGuideQuestFinishState())
				{
					int unFinishPreGuideQuestId = ActivityBaseData.GetUnFinishPreGuideQuestId();
					if (unFinishPreGuideQuestId > 0)
					{
						UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
					}
				}
				else
				{
					UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenMainRootView());
				}
			}
		});
	}

	private void OnTimeLimitRewardButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballLimitedRewardView, ActivityBaseData);
	}

	private void OnPermanentRewardButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballPermanentRewardView, ActivityBaseData);
	}

	private void OnRecommendTaskBtnClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DirectTrainRecommendQuest);
		Action value = () =>
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetRecommendTaskId());
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RefreshRecommendTaskTips()
	{
		if (RecommendQuestTipsSubPanel == null)
		{
			return;
		}
		PinballActivityData activityBaseData = ActivityBaseData;
		if (activityBaseData.GetRecommendTaskId() == 0)
		{
			RecommendQuestTipsSubPanel.SetUiActive(visibility: false);
			return;
		}
		bool flag = !activityBaseData.IsRecommendTaskFinished();
		RecommendQuestTipsSubPanel.SetUiActive(flag);
		if (flag)
		{
			string recommendTaskDisplayName = activityBaseData.GetRecommendTaskDisplayName();
			string recommendTaskTips = activityBaseData.GetRecommendTaskTips();
			if (StringUtils.IsEmpty(recommendTaskTips))
			{
				RecommendQuestTipsSubPanel.SetTipsTxt(recommendTaskDisplayName);
				return;
			}
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(recommendTaskTips, (string)null);
			string tipsTxt = (StringUtils.IsEmpty(localTextNew) ? recommendTaskDisplayName : StringUtils.Format(localTextNew, new string[1] { recommendTaskDisplayName }));
			RecommendQuestTipsSubPanel.SetTipsTxt(tipsTxt);
		}
	}
}
