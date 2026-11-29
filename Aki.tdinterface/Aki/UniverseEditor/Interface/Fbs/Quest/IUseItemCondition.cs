using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseItemCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUseItemCondition GetRootAsIUseItemCondition(ByteBuffer _bb)
	{
		return GetRootAsIUseItemCondition(_bb, default);
	}

	public static IUseItemCondition GetRootAsIUseItemCondition(ByteBuffer _bb, IUseItemCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseItemCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUseItemCondition> CreateIUseItemCondition(FlatBufferBuilder builder, int ItemId = 0, int Count = 0, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPreConditions(builder, PreConditionsOffset);
		AddCount(builder, Count);
		AddItemId(builder, ItemId);
		AddType(builder, Type);
		return EndIUseItemCondition(builder);
	}

	public static void StartIUseItemCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(0, itemId, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(1, count, 0);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(2, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, preConditionsOffset.Value, 0);
	}

	public static Offset<IUseItemCondition> EndIUseItemCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUseItemCondition>(builder.EndTable());
	}

	public IUseItemConditionT UnPack()
	{
		IUseItemConditionT useItemConditionT = new IUseItemConditionT();
		UnPackTo(useItemConditionT);
		return useItemConditionT;
	}

	public void UnPackTo(IUseItemConditionT _o)
	{
		_o.ItemId = ItemId;
		_o.Count = Count;
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
	}

	public static Offset<IUseItemCondition> Pack(FlatBufferBuilder builder, IUseItemConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		return CreateIUseItemCondition(builder, _o.ItemId, _o.Count, _o.Type, preConditionsOffset);
	}
}
