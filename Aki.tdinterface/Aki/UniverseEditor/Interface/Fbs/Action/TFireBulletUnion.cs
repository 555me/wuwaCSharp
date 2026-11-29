using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TFireBulletUnion
{
	public TFireBullet Type { get; set; }

	public object Value { get; set; }

	public TFireBulletUnion()
	{
		Type = TFireBullet.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFireBulletForwardFrontT AsIFireBulletForwardFront()
	{
		return As<IFireBulletForwardFrontT>();
	}

	public static TFireBulletUnion FromIFireBulletForwardFront(IFireBulletForwardFrontT _ifirebulletforwardfront)
	{
		return new TFireBulletUnion
		{
			Type = TFireBullet.IFireBulletForwardFront,
			Value = _ifirebulletforwardfront
		};
	}

	public IFireBulletTrackPositionT AsIFireBulletTrackPosition()
	{
		return As<IFireBulletTrackPositionT>();
	}

	public static TFireBulletUnion FromIFireBulletTrackPosition(IFireBulletTrackPositionT _ifirebullettrackposition)
	{
		return new TFireBulletUnion
		{
			Type = TFireBullet.IFireBulletTrackPosition,
			Value = _ifirebullettrackposition
		};
	}

	public IFireBulletTrackTargetT AsIFireBulletTrackTarget()
	{
		return As<IFireBulletTrackTargetT>();
	}

	public static TFireBulletUnion FromIFireBulletTrackTarget(IFireBulletTrackTargetT _ifirebullettracktarget)
	{
		return new TFireBulletUnion
		{
			Type = TFireBullet.IFireBulletTrackTarget,
			Value = _ifirebullettracktarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFireBulletUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFireBullet.IFireBulletForwardFront => IFireBulletForwardFront.Pack(builder, _o.AsIFireBulletForwardFront()).Value, 
			TFireBullet.IFireBulletTrackPosition => IFireBulletTrackPosition.Pack(builder, _o.AsIFireBulletTrackPosition()).Value, 
			TFireBullet.IFireBulletTrackTarget => IFireBulletTrackTarget.Pack(builder, _o.AsIFireBulletTrackTarget()).Value, 
			_ => 0, 
		};
	}
}
