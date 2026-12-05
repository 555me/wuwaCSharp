using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IDungeonQuestPreCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IQuestPreConditionDungeonId? Dungeon
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestPreConditionDungeonId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDungeonQuestPreCondition GetRootAsIDungeonQuestPreCondition(ByteBuffer _bb)
	{
		return GetRootAsIDungeonQuestPreCondition(_bb, default);
	}

	public static IDungeonQuestPreCondition GetRootAsIDungeonQuestPreCondition(ByteBuffer _bb, IDungeonQuestPreCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDungeonQuestPreCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDungeonQuestPreCondition> CreateIDungeonQuestPreCondition(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, Offset<IQuestPreConditionDungeonId> DungeonOffset = default(Offset<IQuestPreConditionDungeonId>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDungeon(builder, DungeonOffset);
		AddType(builder, Type);
		return EndIDungeonQuestPreCondition(builder);
	}

	public static void StartIDungeonQuestPreCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDungeon(FlatBufferBuilder builder, Offset<IQuestPreConditionDungeonId> dungeonOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dungeonOffset.Value, 0);
	}

	public static Offset<IDungeonQuestPreCondition> EndIDungeonQuestPreCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDungeonQuestPreCondition>(builder.EndTable());
	}

	public IDungeonQuestPreConditionT UnPack()
	{
		IDungeonQuestPreConditionT dungeonQuestPreConditionT = new IDungeonQuestPreConditionT();
		UnPackTo(dungeonQuestPreConditionT);
		return dungeonQuestPreConditionT;
	}

	public void UnPackTo(IDungeonQuestPreConditionT _o)
	{
		_o.Type = Type;
		_o.Dungeon = (Dungeon.HasValue ? Dungeon.Value.UnPack() : null);
	}

	public static Offset<IDungeonQuestPreCondition> Pack(FlatBufferBuilder builder, IDungeonQuestPreConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IQuestPreConditionDungeonId> dungeonOffset = ((_o.Dungeon == null) ? default(Offset<IQuestPreConditionDungeonId>) : IQuestPreConditionDungeonId.Pack(builder, _o.Dungeon));
		return CreateIDungeonQuestPreCondition(builder, _o.Type, dungeonOffset);
	}
}
