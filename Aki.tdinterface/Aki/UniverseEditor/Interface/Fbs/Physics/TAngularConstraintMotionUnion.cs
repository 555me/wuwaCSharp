using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Physics;

public class TAngularConstraintMotionUnion
{
	public TAngularConstraintMotion Type { get; set; }

	public object Value { get; set; }

	public TAngularConstraintMotionUnion()
	{
		Type = TAngularConstraintMotion.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAcmFreeT AsIAcmFree()
	{
		return As<IAcmFreeT>();
	}

	public static TAngularConstraintMotionUnion FromIAcmFree(IAcmFreeT _iacmfree)
	{
		return new TAngularConstraintMotionUnion
		{
			Type = TAngularConstraintMotion.IAcmFree,
			Value = _iacmfree
		};
	}

	public IAcmLimitedT AsIAcmLimited()
	{
		return As<IAcmLimitedT>();
	}

	public static TAngularConstraintMotionUnion FromIAcmLimited(IAcmLimitedT _iacmlimited)
	{
		return new TAngularConstraintMotionUnion
		{
			Type = TAngularConstraintMotion.IAcmLimited,
			Value = _iacmlimited
		};
	}

	public IAcmLockedT AsIAcmLocked()
	{
		return As<IAcmLockedT>();
	}

	public static TAngularConstraintMotionUnion FromIAcmLocked(IAcmLockedT _iacmlocked)
	{
		return new TAngularConstraintMotionUnion
		{
			Type = TAngularConstraintMotion.IAcmLocked,
			Value = _iacmlocked
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAngularConstraintMotionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAngularConstraintMotion.IAcmFree => IAcmFree.Pack(builder, _o.AsIAcmFree()).Value, 
			TAngularConstraintMotion.IAcmLimited => IAcmLimited.Pack(builder, _o.AsIAcmLimited()).Value, 
			TAngularConstraintMotion.IAcmLocked => IAcmLocked.Pack(builder, _o.AsIAcmLocked()).Value, 
			_ => 0, 
		};
	}
}
