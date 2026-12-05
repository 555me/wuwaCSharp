using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevitateMagnetComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int MoveSpeed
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

	public int Test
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

	public static ILevitateMagnetComponent GetRootAsILevitateMagnetComponent(ByteBuffer _bb)
	{
		return GetRootAsILevitateMagnetComponent(_bb, default);
	}

	public static ILevitateMagnetComponent GetRootAsILevitateMagnetComponent(ByteBuffer _bb, ILevitateMagnetComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevitateMagnetComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevitateMagnetComponent> CreateILevitateMagnetComponent(FlatBufferBuilder builder, bool Disabled = false, int MoveSpeed = 0, int Test = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTest(builder, Test);
		AddMoveSpeed(builder, MoveSpeed);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndILevitateMagnetComponent(builder);
	}

	public static void StartILevitateMagnetComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMoveSpeed(FlatBufferBuilder builder, int moveSpeed)
	{
		builder.AddInt(1, moveSpeed, 0);
	}

	public static void AddTest(FlatBufferBuilder builder, int test)
	{
		builder.AddInt(2, test, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ILevitateMagnetComponent> EndILevitateMagnetComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevitateMagnetComponent>(builder.EndTable());
	}

	public ILevitateMagnetComponentT UnPack()
	{
		ILevitateMagnetComponentT levitateMagnetComponentT = new ILevitateMagnetComponentT();
		UnPackTo(levitateMagnetComponentT);
		return levitateMagnetComponentT;
	}

	public void UnPackTo(ILevitateMagnetComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MoveSpeed = MoveSpeed;
		_o.Test = Test;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevitateMagnetComponent> Pack(FlatBufferBuilder builder, ILevitateMagnetComponentT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILevitateMagnetComponent(builder, _o.Disabled, _o.MoveSpeed, _o.Test, _o.NullMask);
	}
}
