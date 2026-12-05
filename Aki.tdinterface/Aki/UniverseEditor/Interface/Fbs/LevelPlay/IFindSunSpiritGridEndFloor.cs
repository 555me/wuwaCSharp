using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritGridEndFloor : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFindSunSpiritGridEndFloor GetRootAsIFindSunSpiritGridEndFloor(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritGridEndFloor(_bb, default);
	}

	public static IFindSunSpiritGridEndFloor GetRootAsIFindSunSpiritGridEndFloor(ByteBuffer _bb, IFindSunSpiritGridEndFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritGridEndFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFindSunSpiritGridEndFloor> CreateIFindSunSpiritGridEndFloor(FlatBufferBuilder builder, EFindSunSpiritGridType Type = EFindSunSpiritGridType.Empty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFindSunSpiritGridEndFloor(builder);
	}

	public static void StartIFindSunSpiritGridEndFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFindSunSpiritGridType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFindSunSpiritGridEndFloor> EndIFindSunSpiritGridEndFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritGridEndFloor>(builder.EndTable());
	}

	public IFindSunSpiritGridEndFloorT UnPack()
	{
		IFindSunSpiritGridEndFloorT findSunSpiritGridEndFloorT = new IFindSunSpiritGridEndFloorT();
		UnPackTo(findSunSpiritGridEndFloorT);
		return findSunSpiritGridEndFloorT;
	}

	public void UnPackTo(IFindSunSpiritGridEndFloorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFindSunSpiritGridEndFloor> Pack(FlatBufferBuilder builder, IFindSunSpiritGridEndFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFindSunSpiritGridEndFloor(builder, _o.Type);
	}
}
