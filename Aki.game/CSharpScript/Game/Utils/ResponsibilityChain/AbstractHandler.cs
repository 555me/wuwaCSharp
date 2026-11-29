using System;

namespace CSharpScript.Game.Utils.ResponsibilityChain;

public abstract class AbstractHandler<T> : IParameterHandler<T> where T : IParameterContext
{
	private const bool ENABLE_RESPONSIBILITY_CHAIN_LOG = true;

	private IParameterHandler<T>? NextHandler;

	public IParameterHandler<T> SetNext(IParameterHandler<T> handler)
	{
		NextHandler = handler;
		return handler;
	}

	public bool Handle(T context)
	{
		if (CanHandle(context))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Current Handler:", GetType().Name);
			buffer[1] = ("NextHandler:", NextHandler?.GetType().Name);
			instance.Info((ELogModule)258, (ELogAuthor)73, "AbstractHandler ExecuteProcessing", (ReadOnlySpan<(string, object)>)buffer);
			ExecuteProcessing(context);
			return true;
		}
		return NextHandler?.Handle(context) ?? false;
	}

	public bool Stop(T context)
	{
		if (ShouldStop(context))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Current Handler:", GetType().Name);
			buffer[1] = ("NextHandler:", NextHandler?.GetType().Name);
			instance.Info((ELogModule)258, (ELogAuthor)73, "AbstractHandler ExecuteStopping", (ReadOnlySpan<(string, object)>)buffer);
			ExecuteStopping(context);
			return true;
		}
		return NextHandler?.Stop(context) ?? false;
	}

	protected abstract bool CanHandle(T context);

	protected abstract bool ShouldStop(T context);

	protected abstract void ExecuteProcessing(T context);

	protected abstract void ExecuteStopping(T context);
}
