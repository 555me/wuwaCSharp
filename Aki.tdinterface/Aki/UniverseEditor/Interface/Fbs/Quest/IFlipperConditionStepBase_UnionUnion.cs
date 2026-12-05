using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlipperConditionStepBase_UnionUnion
{
	public IFlipperConditionStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFlipperConditionStepBase_UnionUnion()
	{
		Type = IFlipperConditionStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFlipperConditionStepBaseT AsIFlipperConditionStepBase()
	{
		return As<IFlipperConditionStepBaseT>();
	}

	public static IFlipperConditionStepBase_UnionUnion FromIFlipperConditionStepBase(IFlipperConditionStepBaseT _iflipperconditionstepbase)
	{
		return new IFlipperConditionStepBase_UnionUnion
		{
			Type = IFlipperConditionStepBase_Union.IFlipperConditionStepBase,
			Value = _iflipperconditionstepbase
		};
	}

	public IFlipperConditionStepFightT AsIFlipperConditionStepFight()
	{
		return As<IFlipperConditionStepFightT>();
	}

	public static IFlipperConditionStepBase_UnionUnion FromIFlipperConditionStepFight(IFlipperConditionStepFightT _iflipperconditionstepfight)
	{
		return new IFlipperConditionStepBase_UnionUnion
		{
			Type = IFlipperConditionStepBase_Union.IFlipperConditionStepFight,
			Value = _iflipperconditionstepfight
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFlipperConditionStepBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFlipperConditionStepBase_Union.IFlipperConditionStepBase => IFlipperConditionStepBase.Pack(builder, _o.AsIFlipperConditionStepBase()).Value, 
			IFlipperConditionStepBase_Union.IFlipperConditionStepFight => IFlipperConditionStepFight.Pack(builder, _o.AsIFlipperConditionStepFight()).Value, 
			_ => 0, 
		};
	}
}
