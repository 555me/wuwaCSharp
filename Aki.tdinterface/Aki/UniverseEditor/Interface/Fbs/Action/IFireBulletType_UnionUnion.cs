using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFireBulletType_UnionUnion
{
	public IFireBulletType_Union Type { get; set; }

	public object Value { get; set; }

	public IFireBulletType_UnionUnion()
	{
		Type = IFireBulletType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFireBulletTypeT AsIFireBulletType()
	{
		return As<IFireBulletTypeT>();
	}

	public static IFireBulletType_UnionUnion FromIFireBulletType(IFireBulletTypeT _ifirebullettype)
	{
		return new IFireBulletType_UnionUnion
		{
			Type = IFireBulletType_Union.IFireBulletType,
			Value = _ifirebullettype
		};
	}

	public IFireBulletTrackTargetT AsIFireBulletTrackTarget()
	{
		return As<IFireBulletTrackTargetT>();
	}

	public static IFireBulletType_UnionUnion FromIFireBulletTrackTarget(IFireBulletTrackTargetT _ifirebullettracktarget)
	{
		return new IFireBulletType_UnionUnion
		{
			Type = IFireBulletType_Union.IFireBulletTrackTarget,
			Value = _ifirebullettracktarget
		};
	}

	public IFireBulletForwardFrontT AsIFireBulletForwardFront()
	{
		return As<IFireBulletForwardFrontT>();
	}

	public static IFireBulletType_UnionUnion FromIFireBulletForwardFront(IFireBulletForwardFrontT _ifirebulletforwardfront)
	{
		return new IFireBulletType_UnionUnion
		{
			Type = IFireBulletType_Union.IFireBulletForwardFront,
			Value = _ifirebulletforwardfront
		};
	}

	public IFireBulletTrackPositionT AsIFireBulletTrackPosition()
	{
		return As<IFireBulletTrackPositionT>();
	}

	public static IFireBulletType_UnionUnion FromIFireBulletTrackPosition(IFireBulletTrackPositionT _ifirebullettrackposition)
	{
		return new IFireBulletType_UnionUnion
		{
			Type = IFireBulletType_Union.IFireBulletTrackPosition,
			Value = _ifirebullettrackposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFireBulletType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFireBulletType_Union.IFireBulletType => IFireBulletType.Pack(builder, _o.AsIFireBulletType()).Value, 
			IFireBulletType_Union.IFireBulletTrackTarget => IFireBulletTrackTarget.Pack(builder, _o.AsIFireBulletTrackTarget()).Value, 
			IFireBulletType_Union.IFireBulletForwardFront => IFireBulletForwardFront.Pack(builder, _o.AsIFireBulletForwardFront()).Value, 
			IFireBulletType_Union.IFireBulletTrackPosition => IFireBulletTrackPosition.Pack(builder, _o.AsIFireBulletTrackPosition()).Value, 
			_ => 0, 
		};
	}
}
