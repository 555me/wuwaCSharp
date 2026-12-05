using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritGridBeginFloor : IFlatbufferObject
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

	public static IFindSunSpiritGridBeginFloor GetRootAsIFindSunSpiritGridBeginFloor(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritGridBeginFloor(_bb, default);
	}

	public static IFindSunSpiritGridBeginFloor GetRootAsIFindSunSpiritGridBeginFloor(ByteBuffer _bb, IFindSunSpiritGridBeginFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritGridBeginFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFindSunSpiritGridBeginFloor> CreateIFindSunSpiritGridBeginFloor(FlatBufferBuilder builder, EFindSunSpiritGridType Type = EFindSunSpiritGridType.Empty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFindSunSpiritGridBeginFloor(builder);
	}

	public static void StartIFindSunSpiritGridBeginFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFindSunSpiritGridType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFindSunSpiritGridBeginFloor> EndIFindSunSpiritGridBeginFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritGridBeginFloor>(builder.EndTable());
	}

	public IFindSunSpiritGridBeginFloorT UnPack()
	{
		IFindSunSpiritGridBeginFloorT findSunSpiritGridBeginFloorT = new IFindSunSpiritGridBeginFloorT();
		UnPackTo(findSunSpiritGridBeginFloorT);
		return findSunSpiritGridBeginFloorT;
	}

	public void UnPackTo(IFindSunSpiritGridBeginFloorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFindSunSpiritGridBeginFloor> Pack(FlatBufferBuilder builder, IFindSunSpiritGridBeginFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFindSunSpiritGridBeginFloor(builder, _o.Type);
	}
}
