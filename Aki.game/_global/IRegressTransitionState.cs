using System;
using CSharpScript.Game.Ui;

public interface IRegressTransitionState
{
	Action<IRegressTransitionState> EndCallBack { get; }

	void Transition(UiViewBase view);

	EActivityRecallTransitionStatus GetNextStatus();

	void End();
}
