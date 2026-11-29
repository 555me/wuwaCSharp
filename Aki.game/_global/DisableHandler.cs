using CSharpScript.Game.Utils.ResponsibilityChain;

public abstract class DisableHandler<T> : AbstractHandler<T> where T : IParameterContext
{
	protected override bool CanHandle(T context)
	{
		return true;
	}

	protected override void ExecuteProcessing(T context)
	{
	}

	protected override void ExecuteStopping(T context)
	{
	}
}
