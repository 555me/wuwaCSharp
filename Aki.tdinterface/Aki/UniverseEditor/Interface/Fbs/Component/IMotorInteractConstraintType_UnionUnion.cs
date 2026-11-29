using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorInteractConstraintType_UnionUnion
{
	public IMotorInteractConstraintType_Union Type { get; set; }

	public object Value { get; set; }

	public IMotorInteractConstraintType_UnionUnion()
	{
		Type = IMotorInteractConstraintType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorInteractConstraintTypeT AsIMotorInteractConstraintType()
	{
		return As<IMotorInteractConstraintTypeT>();
	}

	public static IMotorInteractConstraintType_UnionUnion FromIMotorInteractConstraintType(IMotorInteractConstraintTypeT _imotorinteractconstrainttype)
	{
		return new IMotorInteractConstraintType_UnionUnion
		{
			Type = IMotorInteractConstraintType_Union.IMotorInteractConstraintType,
			Value = _imotorinteractconstrainttype
		};
	}

	public IFaceToTargetMotorInteractConstraintT AsIFaceToTargetMotorInteractConstraint()
	{
		return As<IFaceToTargetMotorInteractConstraintT>();
	}

	public static IMotorInteractConstraintType_UnionUnion FromIFaceToTargetMotorInteractConstraint(IFaceToTargetMotorInteractConstraintT _ifacetotargetmotorinteractconstraint)
	{
		return new IMotorInteractConstraintType_UnionUnion
		{
			Type = IMotorInteractConstraintType_Union.IFaceToTargetMotorInteractConstraint,
			Value = _ifacetotargetmotorinteractconstraint
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMotorInteractConstraintType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMotorInteractConstraintType_Union.IMotorInteractConstraintType => IMotorInteractConstraintType.Pack(builder, _o.AsIMotorInteractConstraintType()).Value, 
			IMotorInteractConstraintType_Union.IFaceToTargetMotorInteractConstraint => IFaceToTargetMotorInteractConstraint.Pack(builder, _o.AsIFaceToTargetMotorInteractConstraint()).Value, 
			_ => 0, 
		};
	}
}
