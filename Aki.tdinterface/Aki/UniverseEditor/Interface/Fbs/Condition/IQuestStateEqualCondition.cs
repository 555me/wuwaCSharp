using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IQuestStateEqualCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int QuestId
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

	public EQuestState State
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EQuestState.InActive;
			}
			return (EQuestState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestStateEqualCondition GetRootAsIQuestStateEqualCondition(ByteBuffer _bb)
	{
		return GetRootAsIQuestStateEqualCondition(_bb, default);
	}

	public static IQuestStateEqualCondition GetRootAsIQuestStateEqualCondition(ByteBuffer _bb, IQuestStateEqualCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestStateEqualCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestStateEqualCondition> CreateIQuestStateEqualCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int QuestId = 0, EQuestState State = EQuestState.InActive, ECompare Compare = ECompare.Eq)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddQuestId(builder, QuestId);
		AddCompare(builder, Compare);
		AddState(builder, State);
		AddType(builder, Type);
		return EndIQuestStateEqualCondition(builder);
	}

	public static void StartIQuestStateEqualCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(1, questId, 0);
	}

	public static void AddState(FlatBufferBuilder builder, EQuestState state)
	{
		builder.AddByte(2, (byte)state, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static Offset<IQuestStateEqualCondition> EndIQuestStateEqualCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestStateEqualCondition>(builder.EndTable());
	}

	public IQuestStateEqualConditionT UnPack()
	{
		IQuestStateEqualConditionT questStateEqualConditionT = new IQuestStateEqualConditionT();
		UnPackTo(questStateEqualConditionT);
		return questStateEqualConditionT;
	}

	public void UnPackTo(IQuestStateEqualConditionT _o)
	{
		_o.Type = Type;
		_o.QuestId = QuestId;
		_o.State = State;
		_o.Compare = Compare;
	}

	public static Offset<IQuestStateEqualCondition> Pack(FlatBufferBuilder builder, IQuestStateEqualConditionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestStateEqualCondition(builder, _o.Type, _o.QuestId, _o.State, _o.Compare);
	}
}
