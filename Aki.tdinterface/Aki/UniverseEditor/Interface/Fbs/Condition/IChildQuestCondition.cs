using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IChildQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestId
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

	public int ChildQuestId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChildQuestCondition GetRootAsIChildQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIChildQuestCondition(_bb, default);
	}

	public static IChildQuestCondition GetRootAsIChildQuestCondition(ByteBuffer _bb, IChildQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChildQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChildQuestCondition> CreateIChildQuestCondition(FlatBufferBuilder builder, int QuestId = 0, int ChildQuestId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddChildQuestId(builder, ChildQuestId);
		AddQuestId(builder, QuestId);
		return EndIChildQuestCondition(builder);
	}

	public static void StartIChildQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(0, questId, 0);
	}

	public static void AddChildQuestId(FlatBufferBuilder builder, int childQuestId)
	{
		builder.AddInt(1, childQuestId, 0);
	}

	public static Offset<IChildQuestCondition> EndIChildQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChildQuestCondition>(builder.EndTable());
	}

	public IChildQuestConditionT UnPack()
	{
		IChildQuestConditionT childQuestConditionT = new IChildQuestConditionT();
		UnPackTo(childQuestConditionT);
		return childQuestConditionT;
	}

	public void UnPackTo(IChildQuestConditionT _o)
	{
		_o.QuestId = QuestId;
		_o.ChildQuestId = ChildQuestId;
	}

	public static Offset<IChildQuestCondition> Pack(FlatBufferBuilder builder, IChildQuestConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChildQuestCondition(builder, _o.QuestId, _o.ChildQuestId);
	}
}
