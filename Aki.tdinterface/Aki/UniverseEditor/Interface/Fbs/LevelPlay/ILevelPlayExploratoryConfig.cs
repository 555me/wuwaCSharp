using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayExploratoryConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayExploratoryCheckTiming When
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayExploratoryCheckTiming.OnCompletion;
			}
			return (ELevelPlayExploratoryCheckTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AddType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaId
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

	public static ILevelPlayExploratoryConfig GetRootAsILevelPlayExploratoryConfig(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayExploratoryConfig(_bb, default);
	}

	public static ILevelPlayExploratoryConfig GetRootAsILevelPlayExploratoryConfig(ByteBuffer _bb, ILevelPlayExploratoryConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayExploratoryConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayExploratoryConfig> CreateILevelPlayExploratoryConfig(FlatBufferBuilder builder, ELevelPlayExploratoryCheckTiming When = ELevelPlayExploratoryCheckTiming.OnCompletion, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), int AddType = 0, int AreaId = 0, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAreaId(builder, AreaId);
		AddAddType(builder, AddType);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddWhen(builder, When);
		return EndILevelPlayExploratoryConfig(builder);
	}

	public static void StartILevelPlayExploratoryConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddWhen(FlatBufferBuilder builder, ELevelPlayExploratoryCheckTiming when)
	{
		builder.AddByte(0, (byte)when, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddAddType(FlatBufferBuilder builder, int addType)
	{
		builder.AddInt(2, addType, 0);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(3, areaId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayExploratoryConfig> EndILevelPlayExploratoryConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayExploratoryConfig>(builder.EndTable());
	}

	public ILevelPlayExploratoryConfigT UnPack()
	{
		ILevelPlayExploratoryConfigT levelPlayExploratoryConfigT = new ILevelPlayExploratoryConfigT();
		UnPackTo(levelPlayExploratoryConfigT);
		return levelPlayExploratoryConfigT;
	}

	public void UnPackTo(ILevelPlayExploratoryConfigT _o)
	{
		_o.When = When;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.AddType = AddType;
		_o.AreaId = AreaId;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayExploratoryConfig> Pack(FlatBufferBuilder builder, ILevelPlayExploratoryConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateILevelPlayExploratoryConfig(builder, _o.When, conditionOffset, _o.AddType, _o.AreaId, _o.NullMask);
	}
}
