using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritGridMutableFloor : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFindSunSpiritGridType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFindSunSpiritGridType.Empty;
			}
			return (EFindSunSpiritGridType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EFindSunSpiritGridState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EFindSunSpiritGridState.Virtual;
			}
			return (EFindSunSpiritGridState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool SpreadDevice
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IFindSunSpiritGridMutableFloor GetRootAsIFindSunSpiritGridMutableFloor(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritGridMutableFloor(_bb, default);
	}

	public static IFindSunSpiritGridMutableFloor GetRootAsIFindSunSpiritGridMutableFloor(ByteBuffer _bb, IFindSunSpiritGridMutableFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritGridMutableFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFindSunSpiritGridMutableFloor> CreateIFindSunSpiritGridMutableFloor(FlatBufferBuilder builder, EFindSunSpiritGridType Type = EFindSunSpiritGridType.Empty, EFindSunSpiritGridState State = EFindSunSpiritGridState.Virtual, bool SpreadDevice = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNullMask(builder, NullMask);
		AddSpreadDevice(builder, SpreadDevice);
		AddState(builder, State);
		AddType(builder, Type);
		return EndIFindSunSpiritGridMutableFloor(builder);
	}

	public static void StartIFindSunSpiritGridMutableFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFindSunSpiritGridType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, EFindSunSpiritGridState state)
	{
		builder.AddByte(1, (byte)state, (byte)0);
	}

	public static void AddSpreadDevice(FlatBufferBuilder builder, bool spreadDevice)
	{
		builder.AddBool(2, spreadDevice, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFindSunSpiritGridMutableFloor> EndIFindSunSpiritGridMutableFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritGridMutableFloor>(builder.EndTable());
	}

	public IFindSunSpiritGridMutableFloorT UnPack()
	{
		IFindSunSpiritGridMutableFloorT findSunSpiritGridMutableFloorT = new IFindSunSpiritGridMutableFloorT();
		UnPackTo(findSunSpiritGridMutableFloorT);
		return findSunSpiritGridMutableFloorT;
	}

	public void UnPackTo(IFindSunSpiritGridMutableFloorT _o)
	{
		_o.Type = Type;
		_o.State = State;
		_o.SpreadDevice = SpreadDevice;
		_o.NullMask = NullMask;
	}

	public static Offset<IFindSunSpiritGridMutableFloor> Pack(FlatBufferBuilder builder, IFindSunSpiritGridMutableFloorT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFindSunSpiritGridMutableFloor(builder, _o.Type, _o.State, _o.SpreadDevice, _o.NullMask);
	}
}
