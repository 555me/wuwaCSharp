public abstract class PeriodExecution : BuffExecution
{
	protected PeriodExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	public abstract override object? OnExecute(params object[] args);

	public override void OnPeriodCallback(ActiveBuffInternal buff)
	{
		TryExecute(buff);
	}
}
