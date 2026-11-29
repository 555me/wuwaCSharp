using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Guide.GroupInfo;

public class GuideGroupInfo
{
	public readonly int Id;

	public readonly StateMachine<GuideGroupInfo, EGuideGroupState>? StateMachine;

	public readonly List<GuideStepInfo> StepInfoList = new List<GuideStepInfo>();

	public bool IsFake;

	public readonly bool IsStandalone;

	internal readonly IReadOnlyList<int>? StandaloneStepIds;

	private Action<bool>? StandaloneCompletedCallback;

	public int CurrentStepIndex = -1;

	public CustomPromise? FinishPromise;

	public HashSet<int>? BreakExcludeStepIdSet;

	public GuideStepInfo? CurrentGuideStep
	{
		get
		{
			if (CurrentStepIndex < 0 || CurrentStepIndex >= StepInfoList.Count)
			{
				return null;
			}
			return StepInfoList[CurrentStepIndex];
		}
	}

	public GuideGroupInfo(int groupId)
		: this(groupId, null, null)
	{
	}

	internal GuideGroupInfo(int groupId, IReadOnlyList<int>? standaloneStepIds, Action<bool>? onStandaloneCompleted)
	{
		Id = groupId;
		StandaloneStepIds = standaloneStepIds;
		IsStandalone = standaloneStepIds != null;
		StandaloneCompletedCallback = onStandaloneCompleted;
		StateMachine = new StateMachine<GuideGroupInfo, EGuideGroupState>(this, (Action<EGuideGroupState, EGuideGroupState>)null);
		StateMachine.AddState<InitState>(EGuideGroupState.Init, (IEntityArgs)null);
		StateMachine.AddState<OpeningState>(EGuideGroupState.Opening, (IEntityArgs)null);
		StateMachine.AddState<ExecutingState>(EGuideGroupState.Executing, (IEntityArgs)null);
		StateMachine.AddState<PendingState>(EGuideGroupState.Pending, (IEntityArgs)null);
		StateMachine.AddState<FinishingState>(EGuideGroupState.Finishing, (IEntityArgs)null);
		StateMachine.Start(EGuideGroupState.Init);
	}

	internal void NotifyStandaloneEnded(bool finished)
	{
		Action<bool>? standaloneCompletedCallback = StandaloneCompletedCallback;
		StandaloneCompletedCallback = null;
		if (FinishPromise != null)
		{
			FinishPromise.SetResult();
			FinishPromise = null;
		}
		standaloneCompletedCallback?.Invoke(finished);
	}

	public bool GetIfPreExecute()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (StepInfoList.Count == 0)
		{
			return false;
		}
		GuideStep config = StepInfoList[0].Config;
		return Math.Abs(config.TimeScale - 1f) > 1E-08f;
	}

	public void SwitchState(EGuideGroupState groupState)
	{
		EGuideGroupState eGuideGroupState = groupState;
		if (groupState == EGuideGroupState.Opening && StateMachine.CurrentState != EGuideGroupState.Init)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导组正在执行中, 不再重复执行", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (groupState == EGuideGroupState.Executing && !CanEnterExecuting())
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导组暂时无法执行, 挂起", default(ReadOnlySpan<(string, object)>));
			eGuideGroupState = EGuideGroupState.Pending;
		}
		if (groupState == EGuideGroupState.Finishing && !IsFake)
		{
			bool? flag = GuideModel.Instance.IsGroupFinished(Id);
			bool flag2 = GuideModel.Instance.IsGroupCanRepeat(Id);
			if (flag == true && !flag2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("GroupId", Id);
				buffer[1] = ("isFinish", flag);
				buffer[2] = ("canRepeat", flag2);
				instance.Error((ELogModule)52, (ELogAuthor)16, "引导组未配置为可重复完成但重复请求完成, 跳过服务端完成步骤", (ReadOnlySpan<(string, object)>)buffer);
				eGuideGroupState = EGuideGroupState.Init;
			}
		}
		StateMachine.Switch(eGuideGroupState);
	}

	public void PumpStep()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (StepInfoList.Count == 0)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导组未配置当前平台的步骤, 执行失败, 中断当前引导组", new ReadOnlySpan<(string, object)>(("组Id", (object)Id)));
			Break();
			return;
		}
		EndCurrentStep();
		int num = CurrentStepIndex + 1;
		if (num >= StepInfoList.Count)
		{
			SwitchState(EGuideGroupState.Finishing);
			return;
		}
		CurrentStepIndex = num;
		GuideStepInfo guideStepInfo = StepInfoList[num];
		GuideStep config;
		if (GuideConfig.Instance.GmMuteTutorial)
		{
			config = guideStepInfo.Config;
			if (config.ContentType == 3)
			{
				guideStepInfo.SwitchState(EGuideStepState.Finish);
				return;
			}
		}
		config = guideStepInfo.Config;
		if (config.BreakCondition != 0)
		{
			LevelGeneralController instance = LevelGeneralController.Instance;
			config = guideStepInfo.Config;
			if (instance.CheckCondition(config.BreakCondition.ToString(), null, false))
			{
				guideStepInfo.SwitchState(EGuideStepState.Break);
				return;
			}
		}
		config = guideStepInfo.Config;
		if (config.SkipCondition != 0)
		{
			LevelGeneralController instance2 = LevelGeneralController.Instance;
			config = guideStepInfo.Config;
			if (instance2.CheckCondition(config.SkipCondition.ToString(), null, false))
			{
				guideStepInfo.SwitchState(EGuideStepState.Finish);
				return;
			}
		}
		guideStepInfo.SwitchState(EGuideStepState.Init);
		guideStepInfo.TryEnterExecuting();
	}

	private void EndCurrentStep()
	{
		int currentStepIndex = CurrentStepIndex;
		if (currentStepIndex >= 0 && currentStepIndex < StepInfoList.Count)
		{
			StepInfoList[currentStepIndex].SwitchState(EGuideStepState.End);
		}
	}

	public void Reset()
	{
		EndCurrentStep();
		CurrentStepIndex = -1;
		SwitchState(EGuideGroupState.Init);
		if (IsStandalone)
		{
			NotifyStandaloneEnded(finished: false);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.GuideGroupRest, Id);
		}
	}

	public bool HasAnyFinishedStep(HashSet<int> stepIdSet)
	{
		for (int i = 0; i < CurrentStepIndex; i++)
		{
			int id = StepInfoList[i].Id;
			if (stepIdSet.Contains(id))
			{
				return true;
			}
		}
		return false;
	}

	public void Break()
	{
		if (StateMachine.CurrentState != EGuideGroupState.Init)
		{
			if (IsStandalone)
			{
				EndCurrentStep();
				CurrentStepIndex = -1;
				SwitchState(EGuideGroupState.Init);
				NotifyStandaloneEnded(finished: false);
			}
			else if (!GuideModel.Instance.IsGroupCanRepeat(Id))
			{
				SwitchState(EGuideGroupState.Finishing);
			}
			else
			{
				SwitchState(EGuideGroupState.Init);
				EventSystem.Instance.Emit(EEventName.GuideGroupBreak, Id);
			}
		}
	}

	public bool CanEnterExecuting()
	{
		if (LoadingModel.Instance.IsLoading || LoadingModel.Instance.IsLoadingView)
		{
			Log.Instance.Warn((ELogModule)52, (ELogAuthor)16, "引导组不能打开, 因为loading还没完成", new ReadOnlySpan<(string, object)>(("组Id", (object)Id)));
			return false;
		}
		return true;
	}

	public bool CheckIsGuideRunning()
	{
		return StateMachine.CurrentState != EGuideGroupState.Init;
	}

	public bool CheckIsGuideRunningWithoutPending()
	{
		EGuideGroupState? currentState = StateMachine.CurrentState;
		EGuideStepState? eGuideStepState = CurrentGuideStep?.StateMachine?.CurrentState;
		if (currentState != EGuideGroupState.Init && currentState != EGuideGroupState.Pending && eGuideStepState != EGuideStepState.Init)
		{
			return eGuideStepState != EGuideStepState.Pending;
		}
		return false;
	}
}
