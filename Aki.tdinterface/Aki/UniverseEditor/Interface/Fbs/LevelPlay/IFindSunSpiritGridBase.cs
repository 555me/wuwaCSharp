using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritGridBase : IFlatbufferObject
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

	public static IFindSunSpiritGridBase GetRootAsIFindSunSpiritGridBase(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritGridBase(_bb, default);
	}

	public static IFindSunSpiritGridBase GetRootAsIFindSunSpiritGridBase(ByteBuffer _bb, IFindSunSpiritGridBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritGridBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFindSunSpiritGridBase> CreateIFindSunSpiritGridBase(FlatBufferBuilder builder, EFindSunSpiritGridType Type = EFindSunSpiritGridType.Empty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFindSunSpiritGridBase(builder);
	}

	public static void StartIFindSunSpiritGridBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFindSunSpiritGridType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFindSunSpiritGridBase> EndIFindSunSpiritGridBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritGridBase>(builder.EndTable());
	}

	public IFindSunSpiritGridBaseT UnPack()
	{
		IFindSunSpiritGridBaseT findSunSpiritGridBaseT = new IFindSunSpiritGridBaseT();
		UnPackTo(findSunSpiritGridBaseT);
		return findSunSpiritGridBaseT;
	}

	public void UnPackTo(IFindSunSpiritGridBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFindSunSpiritGridBase> Pack(FlatBufferBuilder builder, IFindSunSpiritGridBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFindSunSpiritGridBase(builder, _o.Type);
	}
}
