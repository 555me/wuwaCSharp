using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementDamage : IFlatbufferObject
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

	public int Physics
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

	public int Ice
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

	public int Fire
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

	public int Thunder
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

	public int Wind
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

	public int Light
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Dark
	{
		get
		{
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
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

	public static IElementDamage GetRootAsIElementDamage(ByteBuffer _bb)
	{
		return GetRootAsIElementDamage(_bb, default);
	}

	public static IElementDamage GetRootAsIElementDamage(ByteBuffer _bb, IElementDamage obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementDamage __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementDamage> CreateIElementDamage(FlatBufferBuilder builder, int DefaultValue = 0, int Physics = 0, int Ice = 0, int Fire = 0, int Thunder = 0, int Wind = 0, int Light = 0, int Dark = 0, byte NullMask = 0)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddDark(builder, Dark);
		AddLight(builder, Light);
		AddWind(builder, Wind);
		AddThunder(builder, Thunder);
		AddFire(builder, Fire);
		AddIce(builder, Ice);
		AddPhysics(builder, Physics);
		AddDefaultValue(builder, DefaultValue);
		AddNullMask(builder, NullMask);
		return EndIElementDamage(builder);
	}

	public static void StartIElementDamage(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddDefaultValue(FlatBufferBuilder builder, int defaultValue)
	{
		builder.AddInt(0, defaultValue, 0);
	}

	public static void AddPhysics(FlatBufferBuilder builder, int physics)
	{
		builder.AddInt(1, physics, 0);
	}

	public static void AddIce(FlatBufferBuilder builder, int ice)
	{
		builder.AddInt(2, ice, 0);
	}

	public static void AddFire(FlatBufferBuilder builder, int fire)
	{
		builder.AddInt(3, fire, 0);
	}

	public static void AddThunder(FlatBufferBuilder builder, int thunder)
	{
		builder.AddInt(4, thunder, 0);
	}

	public static void AddWind(FlatBufferBuilder builder, int wind)
	{
		builder.AddInt(5, wind, 0);
	}

	public static void AddLight(FlatBufferBuilder builder, int light)
	{
		builder.AddInt(6, light, 0);
	}

	public static void AddDark(FlatBufferBuilder builder, int dark)
	{
		builder.AddInt(7, dark, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IElementDamage> EndIElementDamage(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementDamage>(builder.EndTable());
	}

	public IElementDamageT UnPack()
	{
		IElementDamageT elementDamageT = new IElementDamageT();
		UnPackTo(elementDamageT);
		return elementDamageT;
	}

	public void UnPackTo(IElementDamageT _o)
	{
		_o.DefaultValue = DefaultValue;
		_o.Physics = Physics;
		_o.Ice = Ice;
		_o.Fire = Fire;
		_o.Thunder = Thunder;
		_o.Wind = Wind;
		_o.Light = Light;
		_o.Dark = Dark;
		_o.NullMask = NullMask;
	}

	public static Offset<IElementDamage> Pack(FlatBufferBuilder builder, IElementDamageT _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIElementDamage(builder, _o.DefaultValue, _o.Physics, _o.Ice, _o.Fire, _o.Thunder, _o.Wind, _o.Light, _o.Dark, _o.NullMask);
	}
}
