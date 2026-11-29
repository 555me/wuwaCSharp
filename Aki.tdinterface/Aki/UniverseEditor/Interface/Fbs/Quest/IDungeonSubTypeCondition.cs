using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDungeonSubTypeCondition : IFlatbufferObject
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

	public EDungeonSubType DungeonSubType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDungeonSubType.Test;
			}
			return (EDungeonSubType)__p.bb.Get(num + __p.bb_pos);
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

	public static IDungeonSubTypeCondition GetRootAsIDungeonSubTypeCondition(ByteBuffer _bb)
	{
		return GetRootAsIDungeonSubTypeCondition(_bb, default);
	}

	public static IDungeonSubTypeCondition GetRootAsIDungeonSubTypeCondition(ByteBuffer _bb, IDungeonSubTypeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDungeonSubTypeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDungeonSubTypeCondition> CreateIDungeonSubTypeCondition(FlatBufferBuilder builder, EDungeonConditionType Type = EDungeonConditionType.DungeonSubType, int Count = 0, bool IsExitDungeon = false, EDungeonSubType DungeonSubType = EDungeonSubType.Test, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCount(builder, Count);
		AddNullMask(builder, NullMask);
		AddDungeonSubType(builder, DungeonSubType);
		AddIsExitDungeon(builder, IsExitDungeon);
		AddType(builder, Type);
		return EndIDungeonSubTypeCondition(builder);
	}

	public static void StartIDungeonSubTypeCondition(FlatBufferBuilder builder)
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

	public static void AddDungeonSubType(FlatBufferBuilder builder, EDungeonSubType dungeonSubType)
	{
		builder.AddByte(3, (byte)dungeonSubType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IDungeonSubTypeCondition> EndIDungeonSubTypeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDungeonSubTypeCondition>(builder.EndTable());
	}

	public IDungeonSubTypeConditionT UnPack()
	{
		IDungeonSubTypeConditionT dungeonSubTypeConditionT = new IDungeonSubTypeConditionT();
		UnPackTo(dungeonSubTypeConditionT);
		return dungeonSubTypeConditionT;
	}

	public void UnPackTo(IDungeonSubTypeConditionT _o)
	{
		_o.Type = Type;
		_o.Count = Count;
		_o.IsExitDungeon = IsExitDungeon;
		_o.DungeonSubType = DungeonSubType;
		_o.NullMask = NullMask;
	}

	public static Offset<IDungeonSubTypeCondition> Pack(FlatBufferBuilder builder, IDungeonSubTypeConditionT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDungeonSubTypeCondition(builder, _o.Type, _o.Count, _o.IsExitDungeon, _o.DungeonSubType, _o.NullMask);
	}
}
