using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowMotion_UnionUnion
{
	public IThrowMotion_Union Type { get; set; }

	public object Value { get; set; }

	public IThrowMotion_UnionUnion()
	{
		Type = IThrowMotion_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IThrowMotionT AsIThrowMotion()
	{
		return As<IThrowMotionT>();
	}

	public static IThrowMotion_UnionUnion FromIThrowMotion(IThrowMotionT _ithrowmotion)
	{
		return new IThrowMotion_UnionUnion
		{
			Type = IThrowMotion_Union.IThrowMotion,
			Value = _ithrowmotion
		};
	}

	public IProjectileMotionT AsIProjectileMotion()
	{
		return As<IProjectileMotionT>();
	}

	public static IThrowMotion_UnionUnion FromIProjectileMotion(IProjectileMotionT _iprojectilemotion)
	{
		return new IThrowMotion_UnionUnion
		{
			Type = IThrowMotion_Union.IProjectileMotion,
			Value = _iprojectilemotion
		};
	}

	public ICircumnutationT AsICircumnutation()
	{
		return As<ICircumnutationT>();
	}

	public static IThrowMotion_UnionUnion FromICircumnutation(ICircumnutationT _icircumnutation)
	{
		return new IThrowMotion_UnionUnion
		{
			Type = IThrowMotion_Union.ICircumnutation,
			Value = _icircumnutation
		};
	}

	public IThrowMotionTrackTargetT AsIThrowMotionTrackTarget()
	{
		return As<IThrowMotionTrackTargetT>();
	}

	public static IThrowMotion_UnionUnion FromIThrowMotionTrackTarget(IThrowMotionTrackTargetT _ithrowmotiontracktarget)
	{
		return new IThrowMotion_UnionUnion
		{
			Type = IThrowMotion_Union.IThrowMotionTrackTarget,
			Value = _ithrowmotiontracktarget
		};
	}

	public IThrowMotionLevitateT AsIThrowMotionLevitate()
	{
		return As<IThrowMotionLevitateT>();
	}

	public static IThrowMotion_UnionUnion FromIThrowMotionLevitate(IThrowMotionLevitateT _ithrowmotionlevitate)
	{
		return new IThrowMotion_UnionUnion
		{
			Type = IThrowMotion_Union.IThrowMotionLevitate,
			Value = _ithrowmotionlevitate
		};
	}

	public IThrowMotionFreeFallT AsIThrowMotionFreeFall()
	{
		return As<IThrowMotionFreeFallT>();
	}

	public static IThrowMotion_UnionUnion FromIThrowMotionFreeFall(IThrowMotionFreeFallT _ithrowmotionfreefall)
	{
		return new IThrowMotion_UnionUnion
		{
			Type = IThrowMotion_Union.IThrowMotionFreeFall,
			Value = _ithrowmotionfreefall
		};
	}

	public static int Pack(FlatBufferBuilder builder, IThrowMotion_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IThrowMotion_Union.IThrowMotion => IThrowMotion.Pack(builder, _o.AsIThrowMotion()).Value, 
			IThrowMotion_Union.IProjectileMotion => IProjectileMotion.Pack(builder, _o.AsIProjectileMotion()).Value, 
			IThrowMotion_Union.ICircumnutation => ICircumnutation.Pack(builder, _o.AsICircumnutation()).Value, 
			IThrowMotion_Union.IThrowMotionTrackTarget => IThrowMotionTrackTarget.Pack(builder, _o.AsIThrowMotionTrackTarget()).Value, 
			IThrowMotion_Union.IThrowMotionLevitate => IThrowMotionLevitate.Pack(builder, _o.AsIThrowMotionLevitate()).Value, 
			IThrowMotion_Union.IThrowMotionFreeFall => IThrowMotionFreeFall.Pack(builder, _o.AsIThrowMotionFreeFall()).Value, 
			_ => 0, 
		};
	}
}
