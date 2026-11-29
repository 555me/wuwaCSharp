using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFireBulletTrackTarget : IFlatbufferObject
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

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool WaitDestroy
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFireBulletTrackTarget GetRootAsIFireBulletTrackTarget(ByteBuffer _bb)
	{
		return GetRootAsIFireBulletTrackTarget(_bb, default);
	}

	public static IFireBulletTrackTarget GetRootAsIFireBulletTrackTarget(ByteBuffer _bb, IFireBulletTrackTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBulletTrackTarget __assign(int _i, ByteBuffer _bb)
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

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}

	public IVehicleEntity TargetAsIVehicleEntity()
	{
		return this.Target<IVehicleEntity>().Value;
	}

	public static Offset<IFireBulletTrackTarget> CreateIFireBulletTrackTarget(FlatBufferBuilder builder, EFireBulletType Type = EFireBulletType.TrackTarget, long BulletId = 0L, TTargetEntity Launcher_type = TTargetEntity.NONE, int LauncherOffset = 0, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, bool WaitDestroy = false, byte NullMask = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddBulletId(builder, BulletId);
		AddTarget(builder, TargetOffset);
		AddLauncher(builder, LauncherOffset);
		AddNullMask(builder, NullMask);
		AddWaitDestroy(builder, WaitDestroy);
		AddTargetType(builder, Target_type);
		AddLauncherType(builder, Launcher_type);
		AddType(builder, Type);
		return EndIFireBulletTrackTarget(builder);
	}

	public static void StartIFireBulletTrackTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(4, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(5, targetOffset, 0);
	}

	public static void AddWaitDestroy(FlatBufferBuilder builder, bool waitDestroy)
	{
		builder.AddBool(6, waitDestroy, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IFireBulletTrackTarget> EndIFireBulletTrackTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBulletTrackTarget>(builder.EndTable());
	}

	public IFireBulletTrackTargetT UnPack()
	{
		IFireBulletTrackTargetT fireBulletTrackTargetT = new IFireBulletTrackTargetT();
		UnPackTo(fireBulletTrackTargetT);
		return fireBulletTrackTargetT;
	}

	public void UnPackTo(IFireBulletTrackTargetT _o)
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
		_o.Target = new TTargetEntityUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Target.Value = (this.Target<IPlayerEntity>().HasValue ? this.Target<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Target.Value = (this.Target<ISelfEntity>().HasValue ? this.Target<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Target.Value = (this.Target<ITargetEntity>().HasValue ? this.Target<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Target.Value = (this.Target<ITriggeredEntity>().HasValue ? this.Target<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.Target.Value = (this.Target<IVehicleEntity>().HasValue ? this.Target<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.WaitDestroy = WaitDestroy;
		_o.NullMask = NullMask;
	}

	public static Offset<IFireBulletTrackTarget> Pack(FlatBufferBuilder builder, IFireBulletTrackTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity launcher_type = ((_o.Launcher != null) ? _o.Launcher.Type : TTargetEntity.NONE);
		int launcherOffset = ((_o.Launcher != null) ? TTargetEntityUnion.Pack(builder, _o.Launcher) : 0);
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		return CreateIFireBulletTrackTarget(builder, _o.Type, _o.BulletId, launcher_type, launcherOffset, target_type, targetOffset, _o.WaitDestroy, _o.NullMask);
	}
}
