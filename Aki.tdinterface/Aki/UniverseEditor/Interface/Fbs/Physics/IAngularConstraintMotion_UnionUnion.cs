using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class IAngularConstraintMotion_UnionUnion
{
	public IAngularConstraintMotion_Union Type { get; set; }

	public object Value { get; set; }

	public IAngularConstraintMotion_UnionUnion()
	{
		Type = IAngularConstraintMotion_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAngularConstraintMotionT AsIAngularConstraintMotion()
	{
		return As<IAngularConstraintMotionT>();
	}

	public static IAngularConstraintMotion_UnionUnion FromIAngularConstraintMotion(IAngularConstraintMotionT _iangularconstraintmotion)
	{
		return new IAngularConstraintMotion_UnionUnion
		{
			Type = IAngularConstraintMotion_Union.IAngularConstraintMotion,
			Value = _iangularconstraintmotion
		};
	}

	public IAcmFreeT AsIAcmFree()
	{
		return As<IAcmFreeT>();
	}

	public static IAngularConstraintMotion_UnionUnion FromIAcmFree(IAcmFreeT _iacmfree)
	{
		return new IAngularConstraintMotion_UnionUnion
		{
			Type = IAngularConstraintMotion_Union.IAcmFree,
			Value = _iacmfree
		};
	}

	public IAcmLimitedT AsIAcmLimited()
	{
		return As<IAcmLimitedT>();
	}

	public static IAngularConstraintMotion_UnionUnion FromIAcmLimited(IAcmLimitedT _iacmlimited)
	{
		return new IAngularConstraintMotion_UnionUnion
		{
			Type = IAngularConstraintMotion_Union.IAcmLimited,
			Value = _iacmlimited
		};
	}

	public IAcmLockedT AsIAcmLocked()
	{
		return As<IAcmLockedT>();
	}

	public static IAngularConstraintMotion_UnionUnion FromIAcmLocked(IAcmLockedT _iacmlocked)
	{
		return new IAngularConstraintMotion_UnionUnion
		{
			Type = IAngularConstraintMotion_Union.IAcmLocked,
			Value = _iacmlocked
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAngularConstraintMotion_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAngularConstraintMotion_Union.IAngularConstraintMotion => IAngularConstraintMotion.Pack(builder, _o.AsIAngularConstraintMotion()).Value, 
			IAngularConstraintMotion_Union.IAcmFree => IAcmFree.Pack(builder, _o.AsIAcmFree()).Value, 
			IAngularConstraintMotion_Union.IAcmLimited => IAcmLimited.Pack(builder, _o.AsIAcmLimited()).Value, 
			IAngularConstraintMotion_Union.IAcmLocked => IAcmLocked.Pack(builder, _o.AsIAcmLocked()).Value, 
			_ => 0, 
		};
	}
}
