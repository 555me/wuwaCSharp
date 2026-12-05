using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TInteractOptionUnion
{
	public TInteractOption Type { get; set; }

	public object Value { get; set; }

	public TInteractOptionUnion()
	{
		Type = TInteractOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractActionsT AsIInteractActions()
	{
		return As<IInteractActionsT>();
	}

	public static TInteractOptionUnion FromIInteractActions(IInteractActionsT _iinteractactions)
	{
		return new TInteractOptionUnion
		{
			Type = TInteractOption.IInteractActions,
			Value = _iinteractactions
		};
	}

	public IInteractFlowT AsIInteractFlow()
	{
		return As<IInteractFlowT>();
	}

	public static TInteractOptionUnion FromIInteractFlow(IInteractFlowT _iinteractflow)
	{
		return new TInteractOptionUnion
		{
			Type = TInteractOption.IInteractFlow,
			Value = _iinteractflow
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInteractOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInteractOption.IInteractActions => IInteractActions.Pack(builder, _o.AsIInteractActions()).Value, 
			TInteractOption.IInteractFlow => IInteractFlow.Pack(builder, _o.AsIInteractFlow()).Value, 
			_ => 0, 
		};
	}
}
