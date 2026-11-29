using System;
using CSharpScript.Game.Ui;

public class RecallShowRewardState : IRegressTransitionState
{
	public Action<IRegressTransitionState> EndCallBack { get; }

	public RecallShowRewardState(Action<IRegressTransitionState> endCallBack)
	{
		EndCallBack = endCallBack;
	}

	public void Transition(UiViewBase view)
	{
	}

	public EActivityRecallTransitionStatus GetNextStatus()
	{
		return EActivityRecallTransitionStatus.WaitToGetReward;
	}

	public void End()
	{
		EndCallBack(this);
	}
}
