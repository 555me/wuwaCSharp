using System;

public class GuessJokerCallbackAction : GuessJokerActionBase
{
	private readonly Action Callback;

	public GuessJokerCallbackAction(Action callback)
	{
		Callback = callback;
	}

	protected override void OnStart()
	{
		Callback();
		Done = true;
	}
}
