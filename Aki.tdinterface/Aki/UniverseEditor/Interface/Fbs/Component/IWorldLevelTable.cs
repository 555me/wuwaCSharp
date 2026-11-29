using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWorldLevelTable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWorldLevelBonus Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWorldLevelBonus.WorldLevelTable;
			}
			return (EWorldLevelBonus)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int WorldLevelBonusId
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

	public static IWorldLevelTable GetRootAsIWorldLevelTable(ByteBuffer _bb)
	{
		return GetRootAsIWorldLevelTable(_bb, default);
	}

	public static IWorldLevelTable GetRootAsIWorldLevelTable(ByteBuffer _bb, IWorldLevelTable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWorldLevelTable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWorldLevelTable> CreateIWorldLevelTable(FlatBufferBuilder builder, EWorldLevelBonus Type = EWorldLevelBonus.WorldLevelTable, int WorldLevelBonusId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddWorldLevelBonusId(builder, WorldLevelBonusId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIWorldLevelTable(builder);
	}

	public static void StartIWorldLevelTable(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EWorldLevelBonus type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddWorldLevelBonusId(FlatBufferBuilder builder, int worldLevelBonusId)
	{
		builder.AddInt(1, worldLevelBonusId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IWorldLevelTable> EndIWorldLevelTable(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWorldLevelTable>(builder.EndTable());
	}

	public IWorldLevelTableT UnPack()
	{
		IWorldLevelTableT worldLevelTableT = new IWorldLevelTableT();
		UnPackTo(worldLevelTableT);
		return worldLevelTableT;
	}

	public void UnPackTo(IWorldLevelTableT _o)
	{
		_o.Type = Type;
		_o.WorldLevelBonusId = WorldLevelBonusId;
		_o.NullMask = NullMask;
	}

	public static Offset<IWorldLevelTable> Pack(FlatBufferBuilder builder, IWorldLevelTableT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWorldLevelTable(builder, _o.Type, _o.WorldLevelBonusId, _o.NullMask);
	}
}
