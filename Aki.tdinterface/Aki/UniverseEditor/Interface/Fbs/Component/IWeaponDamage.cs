using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWeaponDamage : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int DefaultValue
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

	public int GreatSword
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

	public int Dagger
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

	public int Pistol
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

	public int Pugilism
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

	public int Ring
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IWeaponDamage GetRootAsIWeaponDamage(ByteBuffer _bb)
	{
		return GetRootAsIWeaponDamage(_bb, default);
	}

	public static IWeaponDamage GetRootAsIWeaponDamage(ByteBuffer _bb, IWeaponDamage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWeaponDamage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWeaponDamage> CreateIWeaponDamage(FlatBufferBuilder builder, int DefaultValue = 0, int GreatSword = 0, int Dagger = 0, int Pistol = 0, int Pugilism = 0, int Ring = 0, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRing(builder, Ring);
		AddPugilism(builder, Pugilism);
		AddPistol(builder, Pistol);
		AddDagger(builder, Dagger);
		AddGreatSword(builder, GreatSword);
		AddDefaultValue(builder, DefaultValue);
		AddNullMask(builder, NullMask);
		return EndIWeaponDamage(builder);
	}

	public static void StartIWeaponDamage(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDefaultValue(FlatBufferBuilder builder, int defaultValue)
	{
		builder.AddInt(0, defaultValue, 0);
	}

	public static void AddGreatSword(FlatBufferBuilder builder, int greatSword)
	{
		builder.AddInt(1, greatSword, 0);
	}

	public static void AddDagger(FlatBufferBuilder builder, int dagger)
	{
		builder.AddInt(2, dagger, 0);
	}

	public static void AddPistol(FlatBufferBuilder builder, int pistol)
	{
		builder.AddInt(3, pistol, 0);
	}

	public static void AddPugilism(FlatBufferBuilder builder, int pugilism)
	{
		builder.AddInt(4, pugilism, 0);
	}

	public static void AddRing(FlatBufferBuilder builder, int ring)
	{
		builder.AddInt(5, ring, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IWeaponDamage> EndIWeaponDamage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWeaponDamage>(builder.EndTable());
	}

	public IWeaponDamageT UnPack()
	{
		IWeaponDamageT weaponDamageT = new IWeaponDamageT();
		UnPackTo(weaponDamageT);
		return weaponDamageT;
	}

	public void UnPackTo(IWeaponDamageT _o)
	{
		_o.DefaultValue = DefaultValue;
		_o.GreatSword = GreatSword;
		_o.Dagger = Dagger;
		_o.Pistol = Pistol;
		_o.Pugilism = Pugilism;
		_o.Ring = Ring;
		_o.NullMask = NullMask;
	}

	public static Offset<IWeaponDamage> Pack(FlatBufferBuilder builder, IWeaponDamageT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWeaponDamage(builder, _o.DefaultValue, _o.GreatSword, _o.Dagger, _o.Pistol, _o.Pugilism, _o.Ring, _o.NullMask);
	}
}
