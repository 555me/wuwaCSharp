using System;

namespace CSharpScript.Game.Module.LevelLoading;

public class CloseLoadingProcess : PendingProcess<EProcessType>
{
	public ELoadingReason Reason;

	public Action Callback;

	public float Duration;

	public string? Context;

	public CloseLoadingProcess(ELoadingReason reason, Action callback, float? duration = null, string? context = null)
		: base(EProcessType.CloseLoading)
	{
		Reason = reason;
		Callback = callback;
		Duration = duration ?? 1f;
		Context = context;
	}
}
