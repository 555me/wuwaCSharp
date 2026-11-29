using System;
using CSharpScript.Game.Ui;

public class RecallRequestRewardState : IRegressTransitionState
{
	public Action<IRegressTransitionState> EndCallBack { get; }

	public RecallRequestRewardState(Action<IRegressTransitionState> endCallBack)
	{
		EndCallBack = endCallBack;
	}

	public void Transition(UiViewBase view)
	{
	}

	public EActivityRecallTransitionStatus GetNextStatus()
	{
		return EActivityRecallTransitionStatus.ReqRewardAndJumpActivity;
	}

	public void End()
	{
		EndCallBack(this);
	}
}
