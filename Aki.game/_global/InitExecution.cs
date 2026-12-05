public abstract class InitExecution : BuffExecution
{
	protected InitExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	public abstract override object? OnExecute(params object[] args);

	public override void OnBuffAddedCallback(ActiveBuffInternal buff, bool isIterable)
	{
		TryExecute(buff, isIterable);
	}
}
