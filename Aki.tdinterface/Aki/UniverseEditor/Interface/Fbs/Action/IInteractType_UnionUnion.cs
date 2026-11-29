using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractType_UnionUnion
{
	public IInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractType_UnionUnion()
	{
		Type = IInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractTypeT AsIInteractType()
	{
		return As<IInteractTypeT>();
	}

	public static IInteractType_UnionUnion FromIInteractType(IInteractTypeT _iinteracttype)
	{
		return new IInteractType_UnionUnion
		{
			Type = IInteractType_Union.IInteractType,
			Value = _iinteracttype
		};
	}

	public IInteractFlowT AsIInteractFlow()
	{
		return As<IInteractFlowT>();
	}

	public static IInteractType_UnionUnion FromIInteractFlow(IInteractFlowT _iinteractflow)
	{
		return new IInteractType_UnionUnion
		{
			Type = IInteractType_Union.IInteractFlow,
			Value = _iinteractflow
		};
	}

	public IInteractActionsT AsIInteractActions()
	{
		return As<IInteractActionsT>();
	}

	public static IInteractType_UnionUnion FromIInteractActions(IInteractActionsT _iinteractactions)
	{
		return new IInteractType_UnionUnion
		{
			Type = IInteractType_Union.IInteractActions,
			Value = _iinteractactions
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractType_Union.IInteractType => IInteractType.Pack(builder, _o.AsIInteractType()).Value, 
			IInteractType_Union.IInteractFlow => IInteractFlow.Pack(builder, _o.AsIInteractFlow()).Value, 
			IInteractType_Union.IInteractActions => IInteractActions.Pack(builder, _o.AsIInteractActions()).Value, 
			_ => 0, 
		};
	}
}
