using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFireBulletEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int X
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Y
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Z
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EBulletLauncher Launcher
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IFireBulletEffect GetRootAsIFireBulletEffect(ByteBuffer _bb)
	{
		return GetRootAsIFireBulletEffect(_bb, default);
	}

	public static IFireBulletEffect GetRootAsIFireBulletEffect(ByteBuffer _bb, IFireBulletEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFireBulletEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFireBulletEffect> CreateIFireBulletEffect(FlatBufferBuilder builder, int Id = 0, int X = 0, int Y = 0, int Z = 0, EBulletLauncher Launcher = EBulletLauncher.Player, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddZ(builder, Z);
		AddY(builder, Y);
		AddX(builder, X);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddLauncher(builder, Launcher);
		return EndIFireBulletEffect(builder);
	}

	public static void StartIFireBulletEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddX(FlatBufferBuilder builder, int x)
	{
		builder.AddInt(1, x, 0);
	}

	public static void AddY(FlatBufferBuilder builder, int y)
	{
		builder.AddInt(2, y, 0);
	}

	public static void AddZ(FlatBufferBuilder builder, int z)
	{
		builder.AddInt(3, z, 0);
	}

	public static void AddLauncher(FlatBufferBuilder builder, EBulletLauncher launcher)
	{
		builder.AddByte(4, (byte)launcher, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IFireBulletEffect> EndIFireBulletEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFireBulletEffect>(builder.EndTable());
	}

	public IFireBulletEffectT UnPack()
	{
		IFireBulletEffectT fireBulletEffectT = new IFireBulletEffectT();
		UnPackTo(fireBulletEffectT);
		return fireBulletEffectT;
	}

	public void UnPackTo(IFireBulletEffectT _o)
	{
		_o.Id = Id;
		_o.X = X;
		_o.Y = Y;
		_o.Z = Z;
		_o.Launcher = Launcher;
		_o.NullMask = NullMask;
	}

	public static Offset<IFireBulletEffect> Pack(FlatBufferBuilder builder, IFireBulletEffectT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFireBulletEffect(builder, _o.Id, _o.X, _o.Y, _o.Z, _o.Launcher, _o.NullMask);
	}
}
