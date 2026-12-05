namespace CSharpScript.Game.Utils.ResponsibilityChain;

public interface IParameterHandler<T> where T : IParameterContext
{
	IParameterHandler<T> SetNext(IParameterHandler<T> handler);

	bool Handle(T context);

	bool Stop(T context);
}
