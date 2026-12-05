using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDungeonCondition : IFlatbufferObject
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

	public static IDungeonCondition GetRootAsIDungeonCondition(ByteBuffer _bb)
	{
		return GetRootAsIDungeonCondition(_bb, default);
	}

	public static IDungeonCondition GetRootAsIDungeonCondition(ByteBuffer _bb, IDungeonCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDungeonCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDungeonCondition> CreateIDungeonCondition(FlatBufferBuilder builder, EDungeonConditionType Type = EDungeonConditionType.DungeonSubType, int Count = 0, bool IsExitDungeon = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCount(builder, Count);
		AddNullMask(builder, NullMask);
		AddIsExitDungeon(builder, IsExitDungeon);
		AddType(builder, Type);
		return EndIDungeonCondition(builder);
	}

	public static void StartIDungeonCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDungeonCondition> EndIDungeonCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDungeonCondition>(builder.EndTable());
	}

	public IDungeonConditionT UnPack()
	{
		IDungeonConditionT dungeonConditionT = new IDungeonConditionT();
		UnPackTo(dungeonConditionT);
		return dungeonConditionT;
	}

	public void UnPackTo(IDungeonConditionT _o)
	{
		_o.Type = Type;
		_o.Count = Count;
		_o.IsExitDungeon = IsExitDungeon;
		_o.NullMask = NullMask;
	}

	public static Offset<IDungeonCondition> Pack(FlatBufferBuilder builder, IDungeonConditionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDungeonCondition(builder, _o.Type, _o.Count, _o.IsExitDungeon, _o.NullMask);
	}
}
