using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class RegressTransitionStateMachine
{
	private Dictionary<EActivityRecallTransitionStatus, IRegressTransitionState>? StateMap;

	private EActivityRecallTransitionStatus? Status;

	private IRegressTransitionState? CurrentState;

	public void Start()
	{
		SetState(EActivityRecallTransitionStatus.Init);
	}

	public void ShutDown()
	{
		StateMap?.Clear();
		StateMap = null;
		CurrentState = null;
	}

	public void PlayNextState()
	{
		if (CurrentState == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("无法自动播放下一个状态, 当前状态为空 State", CurrentState);
			buffer[1] = ("当前状态", Status);
			instance.Warn((ELogModule)245, (ELogAuthor)64, "回归活动->RecallTransitionStateMachine.PlayNextState->", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			CurrentState.End();
		}
	}

	public void SetState(EActivityRecallTransitionStatus status)
	{
		if (status == EActivityRecallTransitionStatus.Finish)
		{
			return;
		}
		IRegressTransitionState state = GetState(status);
		if (state != null)
		{
			CurrentState = state;
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.ActivityRegressStartupView);
			if (viewByName != null)
			{
				Status = status;
				state.Transition(viewByName);
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("播放状态异常, ActivityRecallStartView界面未加载, 目标状态", status);
			buffer[1] = ("当前状态", Status);
			instance.Warn((ELogModule)245, (ELogAuthor)64, "回归活动->RecallTransitionStateMachine.SetState->", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnEndCallBack(IRegressTransitionState state)
	{
		NextState(state);
	}

	private void NextState(IRegressTransitionState state)
	{
		if (CurrentState != null && state != CurrentState)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("状态切换异常，结束状态与当前状态不对称, EndState", state);
			buffer[1] = ("CurrentState", CurrentState);
			instance.Warn((ELogModule)245, (ELogAuthor)64, "回归活动->RecallTransitionStateMachine.OnTransitionComplete->", (ReadOnlySpan<(string, object)>)buffer);
		}
		CurrentState = null;
		EActivityRecallTransitionStatus nextStatus = state.GetNextStatus();
		SetState(nextStatus);
	}

	private IRegressTransitionState? GetState(EActivityRecallTransitionStatus status)
	{
		if (StateMap == null)
		{
			StateMap = new Dictionary<EActivityRecallTransitionStatus, IRegressTransitionState>();
		}
		if (!StateMap.TryGetValue(status, out IRegressTransitionState value))
		{
			switch (status)
			{
			case EActivityRecallTransitionStatus.Init:
				value = new RecallShowRewardState(OnEndCallBack);
				break;
			case EActivityRecallTransitionStatus.WaitToGetReward:
				value = new RecallRequestRewardState(OnEndCallBack);
				break;
			case EActivityRecallTransitionStatus.ReqRewardAndJumpActivity:
				value = new RecallFinishState(OnEndCallBack);
				break;
			default:
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("播放状态异常, 在未定义对应的状态, 目标状态", status);
				buffer[1] = ("当前状态", Status);
				instance.Error((ELogModule)245, (ELogAuthor)64, "回归活动->RecallTransitionStateMachine.GetState->", (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
			}
		}
		if (value != null)
		{
			StateMap[status] = value;
		}
		return value;
	}
}
