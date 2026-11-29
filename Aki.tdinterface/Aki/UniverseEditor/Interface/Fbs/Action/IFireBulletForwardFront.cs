using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFireBulletForwardFront : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFireBulletForwardFront GetRootAsIFireBulletForwardFront(ByteBuffer _bb)
	{
		return GetRootAsIFireBulletForwardFront(_bb, default);
	}

	public static IFireBulletForwardFront GetRootAsIFireBulletForwardFront(ByteBuffer _bb, IFireBulletForwardFront obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBulletForwardFront __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IFireBulletForwardFront> CreateIFireBulletForwardFront(FlatBufferBuilder builder, EFireBulletType Type = EFireBulletType.TrackTarget, long BulletId = 0L, TTargetEntity Launcher_type = TTargetEntity.NONE, int LauncherOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBulletId(builder, BulletId);
		AddLauncher(builder, LauncherOffset);
		AddLauncherType(builder, Launcher_type);
		AddType(builder, Type);
		return EndIFireBulletForwardFront(builder);
	}

	public static void StartIFireBulletForwardFront(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFireBulletType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(1, bulletId, 0L);
	}

	public static void AddLauncherType(FlatBufferBuilder builder, TTargetEntity launcherType)
	{
		builder.AddByte(2, (byte)launcherType, (byte)0);
	}

	public static void AddLauncher(FlatBufferBuilder builder, int launcherOffset)
	{
		builder.AddOffset(3, launcherOffset, 0);
	}

	public static Offset<IFireBulletForwardFront> EndIFireBulletForwardFront(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBulletForwardFront>(builder.EndTable());
	}

	public IFireBulletForwardFrontT UnPack()
	{
		IFireBulletForwardFrontT fireBulletForwardFrontT = new IFireBulletForwardFrontT();
		UnPackTo(fireBulletForwardFrontT);
		return fireBulletForwardFrontT;
	}

	public void UnPackTo(IFireBulletForwardFrontT _o)
	{
		_o.Type = Type;
		_o.BulletId = BulletId;
		_o.Launcher = new TTargetEntityUnion();
		_o.Launcher.Type = LauncherType;
		switch (LauncherType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Launcher.Value = (this.Launcher<IPlayerEntity>().HasValue ? this.Launcher<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Launcher.Value = (this.Launcher<ISelfEntity>().HasValue ? this.Launcher<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Launcher.Value = (this.Launcher<ITargetEntity>().HasValue ? this.Launcher<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Launcher.Value = (this.Launcher<ITriggeredEntity>().HasValue ? this.Launcher<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.Launcher.Value = (this.Launcher<IVehicleEntity>().HasValue ? this.Launcher<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFireBulletForwardFront> Pack(FlatBufferBuilder builder, IFireBulletForwardFrontT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity launcher_type = ((_o.Launcher != null) ? _o.Launcher.Type : TTargetEntity.NONE);
		int launcherOffset = ((_o.Launcher != null) ? TTargetEntityUnion.Pack(builder, _o.Launcher) : 0);
		return CreateIFireBulletForwardFront(builder, _o.Type, _o.BulletId, launcher_type, launcherOffset);
	}
}
