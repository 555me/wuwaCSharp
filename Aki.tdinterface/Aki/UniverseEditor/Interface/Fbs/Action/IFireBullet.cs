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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<IFireBullet> CreateIFireBullet(FlatBufferBuilder builder, TFireBullet Type_type = TFireBullet.NONE, int TypeOffset = 0, EBulletLauncher Launcher = EBulletLauncher.Player, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddType(builder, TypeOffset);
		AddNullMask(builder, NullMask);
		AddLauncher(builder, Launcher);
		AddTypeType(builder, Type_type);
		return EndIFireBullet(builder);
	}

	public static void StartIFireBullet(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTypeType(FlatBufferBuilder builder, TFireBullet typeType)
	{
		builder.AddByte(0, (byte)typeType, (byte)0);
	}

	public static void AddType(FlatBufferBuilder builder, int typeOffset)
	{
		builder.AddOffset(1, typeOffset, 0);
	}

	public static void AddLauncher(FlatBufferBuilder builder, EBulletLauncher launcher)
	{
		builder.AddByte(2, (byte)launcher, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFireBullet> EndIFireBullet(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBullet>(builder.EndTable());
	}

	public IFireBulletT UnPack()
	{
		IFireBulletT fireBulletT = new IFireBulletT();
		UnPackTo(fireBulletT);
		return fireBulletT;
	}

	public void UnPackTo(IFireBulletT _o)
	{
		_o.Type = new TFireBulletUnion();
		_o.Type.Type = TypeType;
		switch (TypeType)
		{
		case TFireBullet.IFireBulletForwardFront:
			_o.Type.Value = (this.Type<IFireBulletForwardFront>().HasValue ? this.Type<IFireBulletForwardFront>().Value.UnPack() : null);
			break;
		case TFireBullet.IFireBulletTrackPosition:
			_o.Type.Value = (this.Type<IFireBulletTrackPosition>().HasValue ? this.Type<IFireBulletTrackPosition>().Value.UnPack() : null);
			break;
		case TFireBullet.IFireBulletTrackTarget:
			_o.Type.Value = (this.Type<IFireBulletTrackTarget>().HasValue ? this.Type<IFireBulletTrackTarget>().Value.UnPack() : null);
			break;
		}
		_o.Launcher = Launcher;
		_o.NullMask = NullMask;
	}

	public static Offset<IFireBullet> Pack(FlatBufferBuilder builder, IFireBulletT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFireBullet type_type = ((_o.Type != null) ? _o.Type.Type : TFireBullet.NONE);
		int typeOffset = ((_o.Type != null) ? TFireBulletUnion.Pack(builder, _o.Type) : 0);
		return CreateIFireBullet(builder, type_type, typeOffset, _o.Launcher, _o.NullMask);
	}
}
