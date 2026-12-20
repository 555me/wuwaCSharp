using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFireBulletTrackPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFireBulletType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFireBulletType.TrackTarget;
			}
			return (EFireBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long BulletId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public TTargetEntity LauncherType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PositionEntityId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IFireBulletTrackPosition GetRootAsIFireBulletTrackPosition(ByteBuffer _bb)
	{
		return GetRootAsIFireBulletTrackPosition(_bb, default);
	}

	public static IFireBulletTrackPosition GetRootAsIFireBulletTrackPosition(ByteBuffer _bb, IFireBulletTrackPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBulletTrackPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Launcher<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity LauncherAsIPlayerEntity()
	{
		return this.Launcher<IPlayerEntity>().Value;
	}

	public ISelfEntity LauncherAsISelfEntity()
	{
		return this.Launcher<ISelfEntity>().Value;
	}

	public ITargetEntity LauncherAsITargetEntity()
	{
		return this.Launcher<ITargetEntity>().Value;
	}

	public ITriggeredEntity LauncherAsITriggeredEntity()
	{
		return this.Launcher<ITriggeredEntity>().Value;
	}

	public IVehicleEntity LauncherAsIVehicleEntity()
	{
		return this.Launcher<IVehicleEntity>().Value;
	}
}
