using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TThrowMotionUnion
{
	public TThrowMotion Type { get; set; }

	public object Value { get; set; }

	public TThrowMotionUnion()
	{
		Type = TThrowMotion.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircumnutationT AsICircumnutation()
	{
		return As<ICircumnutationT>();
	}

	public static TThrowMotionUnion FromICircumnutation(ICircumnutationT _icircumnutation)
	{
		return new TThrowMotionUnion
		{
			Type = TThrowMotion.ICircumnutation,
			Value = _icircumnutation
		};
	}

	public IProjectileMotionT AsIProjectileMotion()
	{
		return As<IProjectileMotionT>();
	}

	public static TThrowMotionUnion FromIProjectileMotion(IProjectileMotionT _iprojectilemotion)
	{
		return new TThrowMotionUnion
		{
			Type = TThrowMotion.IProjectileMotion,
			Value = _iprojectilemotion
		};
	}

	public IThrowMotionFreeFallT AsIThrowMotionFreeFall()
	{
		return As<IThrowMotionFreeFallT>();
	}

	public static TThrowMotionUnion FromIThrowMotionFreeFall(IThrowMotionFreeFallT _ithrowmotionfreefall)
	{
		return new TThrowMotionUnion
		{
			Type = TThrowMotion.IThrowMotionFreeFall,
			Value = _ithrowmotionfreefall
		};
	}

	public IThrowMotionLevitateT AsIThrowMotionLevitate()
	{
		return As<IThrowMotionLevitateT>();
	}

	public static TThrowMotionUnion FromIThrowMotionLevitate(IThrowMotionLevitateT _ithrowmotionlevitate)
	{
		return new TThrowMotionUnion
		{
			Type = TThrowMotion.IThrowMotionLevitate,
			Value = _ithrowmotionlevitate
		};
	}

	public IThrowMotionTrackTargetT AsIThrowMotionTrackTarget()
	{
		return As<IThrowMotionTrackTargetT>();
	}

	public static TThrowMotionUnion FromIThrowMotionTrackTarget(IThrowMotionTrackTargetT _ithrowmotiontracktarget)
	{
		return new TThrowMotionUnion
		{
			Type = TThrowMotion.IThrowMotionTrackTarget,
			Value = _ithrowmotiontracktarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TThrowMotionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TThrowMotion.ICircumnutation => ICircumnutation.Pack(builder, _o.AsICircumnutation()).Value, 
			TThrowMotion.IProjectileMotion => IProjectileMotion.Pack(builder, _o.AsIProjectileMotion()).Value, 
			TThrowMotion.IThrowMotionFreeFall => IThrowMotionFreeFall.Pack(builder, _o.AsIThrowMotionFreeFall()).Value, 
			TThrowMotion.IThrowMotionLevitate => IThrowMotionLevitate.Pack(builder, _o.AsIThrowMotionLevitate()).Value, 
			TThrowMotion.IThrowMotionTrackTarget => IThrowMotionTrackTarget.Pack(builder, _o.AsIThrowMotionTrackTarget()).Value, 
			_ => 0, 
		};
	}
}
