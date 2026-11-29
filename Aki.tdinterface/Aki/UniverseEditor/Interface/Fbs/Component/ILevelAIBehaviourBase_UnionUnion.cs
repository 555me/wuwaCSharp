using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAIBehaviourBase_UnionUnion
{
	public ILevelAIBehaviourBase_Union Type { get; set; }

	public object Value { get; set; }

	public ILevelAIBehaviourBase_UnionUnion()
	{
		Type = ILevelAIBehaviourBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILevelAIBehaviourBaseT AsILevelAIBehaviourBase()
	{
		return As<ILevelAIBehaviourBaseT>();
	}

	public static ILevelAIBehaviourBase_UnionUnion FromILevelAIBehaviourBase(ILevelAIBehaviourBaseT _ilevelaibehaviourbase)
	{
		return new ILevelAIBehaviourBase_UnionUnion
		{
			Type = ILevelAIBehaviourBase_Union.ILevelAIBehaviourBase,
			Value = _ilevelaibehaviourbase
		};
	}

	public ILevelAIBehaviourSplineT AsILevelAIBehaviourSpline()
	{
		return As<ILevelAIBehaviourSplineT>();
	}

	public static ILevelAIBehaviourBase_UnionUnion FromILevelAIBehaviourSpline(ILevelAIBehaviourSplineT _ilevelaibehaviourspline)
	{
		return new ILevelAIBehaviourBase_UnionUnion
		{
			Type = ILevelAIBehaviourBase_Union.ILevelAIBehaviourSpline,
			Value = _ilevelaibehaviourspline
		};
	}

	public IInteractBehaviourActionsT AsIInteractBehaviourActions()
	{
		return As<IInteractBehaviourActionsT>();
	}

	public static ILevelAIBehaviourBase_UnionUnion FromIInteractBehaviourActions(IInteractBehaviourActionsT _iinteractbehaviouractions)
	{
		return new ILevelAIBehaviourBase_UnionUnion
		{
			Type = ILevelAIBehaviourBase_Union.IInteractBehaviourActions,
			Value = _iinteractbehaviouractions
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILevelAIBehaviourBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILevelAIBehaviourBase_Union.ILevelAIBehaviourBase => ILevelAIBehaviourBase.Pack(builder, _o.AsILevelAIBehaviourBase()).Value, 
			ILevelAIBehaviourBase_Union.ILevelAIBehaviourSpline => ILevelAIBehaviourSpline.Pack(builder, _o.AsILevelAIBehaviourSpline()).Value, 
			ILevelAIBehaviourBase_Union.IInteractBehaviourActions => IInteractBehaviourActions.Pack(builder, _o.AsIInteractBehaviourActions()).Value, 
			_ => 0, 
		};
	}
}
