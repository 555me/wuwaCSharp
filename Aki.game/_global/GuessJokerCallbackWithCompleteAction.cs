using System;

public class GuessJokerCallbackWithCompleteAction : GuessJokerActionBase
{
	private readonly Action<Action> Callback;

	public GuessJokerCallbackWithCompleteAction(Action<Action> callback)
	{
		Callback = callback;
	}

	protected override void OnStart()
	{
		Callback(() =>
		{
			Done = true;
		});
	}
}
