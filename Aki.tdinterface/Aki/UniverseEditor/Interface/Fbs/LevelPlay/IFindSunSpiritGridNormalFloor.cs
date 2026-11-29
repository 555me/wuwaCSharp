using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritGridNormalFloor : IFlatbufferObject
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

	public bool SpreadDevice
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IFindSunSpiritGridNormalFloor GetRootAsIFindSunSpiritGridNormalFloor(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritGridNormalFloor(_bb, default);
	}

	public static IFindSunSpiritGridNormalFloor GetRootAsIFindSunSpiritGridNormalFloor(ByteBuffer _bb, IFindSunSpiritGridNormalFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritGridNormalFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFindSunSpiritGridNormalFloor> CreateIFindSunSpiritGridNormalFloor(FlatBufferBuilder builder, EFindSunSpiritGridType Type = EFindSunSpiritGridType.Empty, bool SpreadDevice = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddSpreadDevice(builder, SpreadDevice);
		AddType(builder, Type);
		return EndIFindSunSpiritGridNormalFloor(builder);
	}

	public static void StartIFindSunSpiritGridNormalFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EFindSunSpiritGridType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpreadDevice(FlatBufferBuilder builder, bool spreadDevice)
	{
		builder.AddBool(1, spreadDevice, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IFindSunSpiritGridNormalFloor> EndIFindSunSpiritGridNormalFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritGridNormalFloor>(builder.EndTable());
	}

	public IFindSunSpiritGridNormalFloorT UnPack()
	{
		IFindSunSpiritGridNormalFloorT findSunSpiritGridNormalFloorT = new IFindSunSpiritGridNormalFloorT();
		UnPackTo(findSunSpiritGridNormalFloorT);
		return findSunSpiritGridNormalFloorT;
	}

	public void UnPackTo(IFindSunSpiritGridNormalFloorT _o)
	{
		_o.Type = Type;
		_o.SpreadDevice = SpreadDevice;
		_o.NullMask = NullMask;
	}

	public static Offset<IFindSunSpiritGridNormalFloor> Pack(FlatBufferBuilder builder, IFindSunSpiritGridNormalFloorT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFindSunSpiritGridNormalFloor(builder, _o.Type, _o.SpreadDevice, _o.NullMask);
	}
}
