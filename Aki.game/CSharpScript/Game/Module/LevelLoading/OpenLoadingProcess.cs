using System;

namespace CSharpScript.Game.Module.LevelLoading;

public class OpenLoadingProcess<T> : PendingProcess<EProcessType>
{
	public ELoadingReason Reason;

	public T Perform;

	public Action Callback;

	public string? Context;

	public object[] Params;

	public OpenLoadingProcess(ELoadingReason reason, T perform, Action callback, string? context, params object[] parameters)
		: base(EProcessType.OpenLoading)
	{
		Reason = reason;
		Perform = perform;
		Callback = callback;
		Context = context;
		Params = parameters;
	}
}
