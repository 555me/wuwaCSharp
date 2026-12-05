using System;

public class CustomSetPlayerControl : CustomActionBase
{
	private readonly bool Forbid;

	private readonly Func<bool, bool> ApplyPlayerControl;

	public CustomSetPlayerControl(bool forbid, Func<bool, bool> applyPlayerControl, Action? callback = null)
	{
		Forbid = forbid;
		ApplyPlayerControl = applyPlayerControl;
		Callback = callback;
	}

	protected override void OnRunAction()
	{
		Finish(ApplyPlayerControl(Forbid));
	}
}
