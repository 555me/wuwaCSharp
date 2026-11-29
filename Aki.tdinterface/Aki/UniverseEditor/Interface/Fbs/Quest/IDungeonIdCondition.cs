using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDungeonIdCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDungeonConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDungeonConditionType.DungeonSubType;
			}
			return (EDungeonConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Count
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

	public bool IsExitDungeon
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

	public int DungeonId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IDungeonIdCondition GetRootAsIDungeonIdCondition(ByteBuffer _bb)
	{
		return GetRootAsIDungeonIdCondition(_bb, default);
	}

	public static IDungeonIdCondition GetRootAsIDungeonIdCondition(ByteBuffer _bb, IDungeonIdCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDungeonIdCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDungeonIdCondition> CreateIDungeonIdCondition(FlatBufferBuilder builder, EDungeonConditionType Type = EDungeonConditionType.DungeonSubType, int Count = 0, bool IsExitDungeon = false, int DungeonId = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDungeonId(builder, DungeonId);
		AddCount(builder, Count);
		AddNullMask(builder, NullMask);
		AddIsExitDungeon(builder, IsExitDungeon);
		AddType(builder, Type);
		return EndIDungeonIdCondition(builder);
	}

	public static void StartIDungeonIdCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EDungeonConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static void AddIsExitDungeon(FlatBufferBuilder builder, bool isExitDungeon)
	{
		builder.AddBool(2, isExitDungeon, false);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(3, dungeonId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IDungeonIdCondition> EndIDungeonIdCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDungeonIdCondition>(builder.EndTable());
	}

	public IDungeonIdConditionT UnPack()
	{
		IDungeonIdConditionT dungeonIdConditionT = new IDungeonIdConditionT();
		UnPackTo(dungeonIdConditionT);
		return dungeonIdConditionT;
	}

	public void UnPackTo(IDungeonIdConditionT _o)
	{
		_o.Type = Type;
		_o.Count = Count;
		_o.IsExitDungeon = IsExitDungeon;
		_o.DungeonId = DungeonId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDungeonIdCondition> Pack(FlatBufferBuilder builder, IDungeonIdConditionT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDungeonIdCondition(builder, _o.Type, _o.Count, _o.IsExitDungeon, _o.DungeonId, _o.NullMask);
	}
}
