using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TLevelAIBehaviourUnion
{
	public TLevelAIBehaviour Type { get; set; }

	public object Value { get; set; }

	public TLevelAIBehaviourUnion()
	{
		Type = TLevelAIBehaviour.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractBehaviourActionsT AsIInteractBehaviourActions()
	{
		return As<IInteractBehaviourActionsT>();
	}

	public static TLevelAIBehaviourUnion FromIInteractBehaviourActions(IInteractBehaviourActionsT _iinteractbehaviouractions)
	{
		return new TLevelAIBehaviourUnion
		{
			Type = TLevelAIBehaviour.IInteractBehaviourActions,
			Value = _iinteractbehaviouractions
		};
	}

	public ILevelAIBehaviourSplineT AsILevelAIBehaviourSpline()
	{
		return As<ILevelAIBehaviourSplineT>();
	}

	public static TLevelAIBehaviourUnion FromILevelAIBehaviourSpline(ILevelAIBehaviourSplineT _ilevelaibehaviourspline)
	{
		return new TLevelAIBehaviourUnion
		{
			Type = TLevelAIBehaviour.ILevelAIBehaviourSpline,
			Value = _ilevelaibehaviourspline
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLevelAIBehaviourUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLevelAIBehaviour.IInteractBehaviourActions => IInteractBehaviourActions.Pack(builder, _o.AsIInteractBehaviourActions()).Value, 
			TLevelAIBehaviour.ILevelAIBehaviourSpline => ILevelAIBehaviourSpline.Pack(builder, _o.AsILevelAIBehaviourSpline()).Value, 
			_ => 0, 
		};
	}
}
