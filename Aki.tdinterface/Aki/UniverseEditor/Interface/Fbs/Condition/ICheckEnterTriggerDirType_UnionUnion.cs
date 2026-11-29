using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEnterTriggerDirType_UnionUnion
{
	public ICheckEnterTriggerDirType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckEnterTriggerDirType_UnionUnion()
	{
		Type = ICheckEnterTriggerDirType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckEnterTriggerDirTypeT AsICheckEnterTriggerDirType()
	{
		return As<ICheckEnterTriggerDirTypeT>();
	}

	public static ICheckEnterTriggerDirType_UnionUnion FromICheckEnterTriggerDirType(ICheckEnterTriggerDirTypeT _icheckentertriggerdirtype)
	{
		return new ICheckEnterTriggerDirType_UnionUnion
		{
			Type = ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirType,
			Value = _icheckentertriggerdirtype
		};
	}

	public ICheckEnterTriggerDirTypeForwardAngleT AsICheckEnterTriggerDirTypeForwardAngle()
	{
		return As<ICheckEnterTriggerDirTypeForwardAngleT>();
	}

	public static ICheckEnterTriggerDirType_UnionUnion FromICheckEnterTriggerDirTypeForwardAngle(ICheckEnterTriggerDirTypeForwardAngleT _icheckentertriggerdirtypeforwardangle)
	{
		return new ICheckEnterTriggerDirType_UnionUnion
		{
			Type = ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirTypeForwardAngle,
			Value = _icheckentertriggerdirtypeforwardangle
		};
	}

	public ICheckEnterTriggerDirTypeVelocityDirAngleT AsICheckEnterTriggerDirTypeVelocityDirAngle()
	{
		return As<ICheckEnterTriggerDirTypeVelocityDirAngleT>();
	}

	public static ICheckEnterTriggerDirType_UnionUnion FromICheckEnterTriggerDirTypeVelocityDirAngle(ICheckEnterTriggerDirTypeVelocityDirAngleT _icheckentertriggerdirtypevelocitydirangle)
	{
		return new ICheckEnterTriggerDirType_UnionUnion
		{
			Type = ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirTypeVelocityDirAngle,
			Value = _icheckentertriggerdirtypevelocitydirangle
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckEnterTriggerDirType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirType => ICheckEnterTriggerDirType.Pack(builder, _o.AsICheckEnterTriggerDirType()).Value, 
			ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirTypeForwardAngle => ICheckEnterTriggerDirTypeForwardAngle.Pack(builder, _o.AsICheckEnterTriggerDirTypeForwardAngle()).Value, 
			ICheckEnterTriggerDirType_Union.ICheckEnterTriggerDirTypeVelocityDirAngle => ICheckEnterTriggerDirTypeVelocityDirAngle.Pack(builder, _o.AsICheckEnterTriggerDirTypeVelocityDirAngle()).Value, 
			_ => 0, 
		};
	}
}
