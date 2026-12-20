using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFireBullet : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TFireBullet TypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TFireBullet.NONE;
			}
			return (TFireBullet)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EBulletLauncher Launcher
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EBulletLauncher.Player;
			}
			return (EBulletLauncher)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFireBullet GetRootAsIFireBullet(ByteBuffer _bb)
	{
		return GetRootAsIFireBullet(_bb, default);
	}

	public static IFireBullet GetRootAsIFireBullet(ByteBuffer _bb, IFireBullet obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBullet __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFireBulletForwardFront TypeAsIFireBulletForwardFront()
	{
		return this.Type<IFireBulletForwardFront>().Value;
	}

	public IFireBulletTrackPosition TypeAsIFireBulletTrackPosition()
	{
		return this.Type<IFireBulletTrackPosition>().Value;
	}

	public IFireBulletTrackTarget TypeAsIFireBulletTrackTarget()
	{
		return this.Type<IFireBulletTrackTarget>().Value;
	}
}
