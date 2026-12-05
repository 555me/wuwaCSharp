using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishDungeonQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TDungeonConditionType ConditionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TDungeonConditionType.NONE;
			}
			return (TDungeonConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishDungeonQuestCondition GetRootAsIFinishDungeonQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishDungeonQuestCondition(_bb, default);
	}

	public static IFinishDungeonQuestCondition GetRootAsIFinishDungeonQuestCondition(ByteBuffer _bb, IFinishDungeonQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishDungeonQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Condition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDungeonIdCondition ConditionAsIDungeonIdCondition()
	{
		return this.Condition<IDungeonIdCondition>().Value;
	}

	public IDungeonSubTypeCondition ConditionAsIDungeonSubTypeCondition()
	{
		return this.Condition<IDungeonSubTypeCondition>().Value;
	}

	public static Offset<IFinishDungeonQuestCondition> CreateIFinishDungeonQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TDungeonConditionType Condition_type = TDungeonConditionType.NONE, int ConditionOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCondition(builder, ConditionOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddConditionType(builder, Condition_type);
		AddType(builder, Type);
		return EndIFinishDungeonQuestCondition(builder);
	}

	public static void StartIFinishDungeonQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddConditionType(FlatBufferBuilder builder, TDungeonConditionType conditionType)
	{
		builder.AddByte(2, (byte)conditionType, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, int conditionOffset)
	{
		builder.AddOffset(3, conditionOffset, 0);
	}

	public static Offset<IFinishDungeonQuestCondition> EndIFinishDungeonQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishDungeonQuestCondition>(builder.EndTable());
	}

	public IFinishDungeonQuestConditionT UnPack()
	{
		IFinishDungeonQuestConditionT finishDungeonQuestConditionT = new IFinishDungeonQuestConditionT();
		UnPackTo(finishDungeonQuestConditionT);
		return finishDungeonQuestConditionT;
	}

	public void UnPackTo(IFinishDungeonQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Condition = new TDungeonConditionTypeUnion();
		_o.Condition.Type = ConditionType;
		switch (ConditionType)
		{
		case TDungeonConditionType.IDungeonIdCondition:
			_o.Condition.Value = (this.Condition<IDungeonIdCondition>().HasValue ? this.Condition<IDungeonIdCondition>().Value.UnPack() : null);
			break;
		case TDungeonConditionType.IDungeonSubTypeCondition:
			_o.Condition.Value = (this.Condition<IDungeonSubTypeCondition>().HasValue ? this.Condition<IDungeonSubTypeCondition>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFinishDungeonQuestCondition> Pack(FlatBufferBuilder builder, IFinishDungeonQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TDungeonConditionType condition_type = ((_o.Condition != null) ? _o.Condition.Type : TDungeonConditionType.NONE);
		int conditionOffset = ((_o.Condition != null) ? TDungeonConditionTypeUnion.Pack(builder, _o.Condition) : 0);
		return CreateIFinishDungeonQuestCondition(builder, _o.Type, preConditionsOffset, condition_type, conditionOffset);
	}
}
