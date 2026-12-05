using System;
using CSharpScript.Game.Ui;

public class RecallFinishState : IRegressTransitionState
{
	public Action<IRegressTransitionState> EndCallBack { get; }

	public RecallFinishState(Action<IRegressTransitionState> endCallBack)
	{
		EndCallBack = endCallBack;
	}

	public void Transition(UiViewBase view)
	{
		((ActivityRegressStartupView)view).GotoActivityViewAndCloseSelf();
		End();
	}

	public EActivityRecallTransitionStatus GetNextStatus()
	{
		return EActivityRecallTransitionStatus.Finish;
	}

	public void End()
	{
		EndCallBack(this);
	}
}
