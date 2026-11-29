using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Guide.StepInfo;

internal class ExecutingState(GuideStepInfo owner, EGuideStepState state, StateMachine<GuideStepInfo, EGuideStepState>? stateMachine = null) : StateBase<GuideStepInfo, EGuideStepState>(owner, state, stateMachine)
{
	private bool IsValid = true;

	private bool IsLimitDistribute;

	private TimerHandle? TimeDilationCheckTimer;

	private TimerHandle? ShowDelayTimer;

	private void OpenGuideView()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		GuideStepInfo stepInfo = base.Owner;
		if (stepInfo.GuideView != null)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "重复打开引导界面", new ReadOnlySpan<(string, object)>(("步骤Id", (object)stepInfo.Id)));
			return;
		}
		GuideStep config = stepInfo.Config;
		if (config.ContentType == 3)
		{
			Nullable guideTutorial = GuideConfig.Instance.GetGuideTutorial(base.Owner.Id);
			bool isPreExecute = base.Owner.OwnerGroup.GetIfPreExecute();
			GuideTutorial value = guideTutorial.Value;
			bool isSilentUnlock = value.SilentUnlock;
			TutorialController instance = TutorialController.Instance;
			value = guideTutorial.Value;
			instance.TryUnlockAndOpenTutorialTip(value.Id, (bool success) =>
			{
				if (!success)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, $"打开教学引导失败, 教学目录请求解锁协议返回失败, 触发打断, 步骤ID: {stepInfo.Id}", default(ReadOnlySpan<(string, object)>));
					base.Owner.SwitchState(EGuideStepState.Break);
				}
				else if (!IsValid)
				{
					Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, $"打开教学引导失败, 当前已退出执行状态, 步骤ID: {stepInfo.Id}", default(ReadOnlySpan<(string, object)>));
				}
				else if (isSilentUnlock)
				{
					Log.Instance.Info((ELogModule)52, (ELogAuthor)75, "图文引导静默解锁", new ReadOnlySpan<(string, object)>(("步骤Id", (object)stepInfo.Id)));
					base.Owner.SwitchState(EGuideStepState.Finish);
				}
				else if (!isPreExecute)
				{
					OpenTutorialGuide(stepInfo);
				}
			});
			if (isPreExecute && !isSilentUnlock)
			{
				OpenTutorialGuide(stepInfo);
			}
		}
		else
		{
			GuideModel.Instance.OpenGuideView(stepInfo);
		}
	}

	private void OpenTutorialGuide(GuideStepInfo stepInfo)
	{
		TutorialListInfo tutorialListInfo = new TutorialListInfo(stepInfo);
		tutorialListInfo.Init();
		GuideModel.Instance.AddTutorialInfo(tutorialListInfo);
	}

	private void ClearShowDelayTimer()
	{
		if (ShowDelayTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(ShowDelayTimer);
			ShowDelayTimer = null;
		}
	}

	private void ClearTimeDilationCheckTimer()
	{
		if (TimeDilationCheckTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimeDilationCheckTimer);
			TimeDilationCheckTimer = null;
		}
	}

	private void StartTimeDilationCheckTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		GuideStep config = base.Owner.Config;
		int duration = config.Duration;
		if (duration == 0 || TimeDilationCheckTimer != null)
		{
			return;
		}
		int realGuaranteedTime = 30000;
		if (duration > 30000)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("步骤Id", base.Owner.Id);
			buffer[1] = ("组Id", base.Owner.OwnerGroup.Id);
			buffer[2] = ("新保底时间", duration);
			instance.Info((ELogModule)52, (ELogAuthor)16, "引导保底时间被配置修改", (ReadOnlySpan<(string, object)>)buffer);
			realGuaranteedTime = duration + 2000;
		}
		TimeDilationCheckTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			TimeDilationCheckTimer = null;
			GuideStep config2 = base.Owner.Config;
			if (config2.IsTimeUpAsFinish)
			{
				base.Owner.SwitchState(EGuideStepState.Finish);
			}
			else
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)16, $"[引导步骤][时停设置超过保底时长({realGuaranteedTime}秒)未清除, 触发保底机制恢复时停, 请检查引导配置触发流程是否合理！]", new ReadOnlySpan<(string, object)>(("步骤Id", (object)base.Owner.Id)));
				base.Owner.SwitchState(EGuideStepState.Break);
			}
		}), (float)realGuaranteedTime, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnEnter(EGuideStepState? lastState)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		IsValid = true;
		GuideStep config = base.Owner.Config;
		float timeScale = config.TimeScale;
		if (config.ContentType == 4)
		{
			GuideModel.Instance.AddFocusGuideGroupToView(base.Owner.OwnerGroup);
		}
		if (timeScale < 1f && !GameModeModel.Instance.IsMulti)
		{
			InputDistributeController.Instance.RefreshInputTag();
			UiTimeDilation.Instance.SetTimeDilationHighLevel(timeScale, "GuideStep");
			StartTimeDilationCheckTimer();
		}
		else if (base.Owner.OwnerGroupPriority > 0)
		{
			StartTimeDilationCheckTimer();
		}
		int showDelay = config.ShowDelay;
		if (showDelay > 0)
		{
			ClearShowDelayTimer();
			ShowDelayTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				ShowDelayTimer = null;
				OnOpenGuideView();
			}), (float)showDelay, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			OnOpenGuideView();
		}
	}

	private void OnOpenGuideView()
	{
		OpenGuideView();
		base.Owner.ViewData.IsAttachToBattleView = UiManager.Instance.IsViewOpen(EUiViewName.BattleView);
		IsLimitDistribute = base.Owner.SetLimitInputDistribute();
	}

	protected override void OnExit(EGuideStepState nextState)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IsValid = false;
		GuideStepInfo owner = base.Owner;
		owner.IsExitingFromExecuting = true;
		GuideStep config = base.Owner.Config;
		if (config.TimeScale < 1f && !GameModeModel.Instance.IsMulti)
		{
			ClearTimeDilationCheckTimer();
			UiTimeDilation.Instance.ResetTimeDilationHighLevel("GuideStep");
			InputDistributeController.Instance.RefreshInputTag();
		}
		else if (base.Owner.OwnerGroupPriority > 0)
		{
			ClearTimeDilationCheckTimer();
		}
		ClearShowDelayTimer();
		GuideBaseView guideView = owner.GuideView;
		if (guideView != null)
		{
			int viewId = guideView.GetViewId();
			if (!guideView.IsDestroyOrDestroying)
			{
				guideView.IgnoreState = true;
				UiManager.Instance.CloseViewById(viewId);
			}
			owner.GuideView = null;
		}
		GuideModel.Instance.RemoveStepViewSingletonMap(owner);
		owner.ClearGuideFocusBehavior();
		owner.ViewData.Clear();
		if (IsLimitDistribute)
		{
			InputDistributeModel.Instance.ClearLimitInputDistributeActions();
		}
		owner.IsExitingFromExecuting = false;
	}
}
