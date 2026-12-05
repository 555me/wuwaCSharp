using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IQuestBranchPageId : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemVarName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemVarName.CommonHotFixVar;
			}
			return (ESystemVarName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int QuestBranchPageId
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

	public static IQuestBranchPageId GetRootAsIQuestBranchPageId(ByteBuffer _bb)
	{
		return GetRootAsIQuestBranchPageId(_bb, default);
	}

	public static IQuestBranchPageId GetRootAsIQuestBranchPageId(ByteBuffer _bb, IQuestBranchPageId obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestBranchPageId __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestBranchPageId> CreateIQuestBranchPageId(FlatBufferBuilder builder, ESystemVarName Type = ESystemVarName.CommonHotFixVar, int QuestBranchPageId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddQuestBranchPageId(builder, QuestBranchPageId);
		AddType(builder, Type);
		return EndIQuestBranchPageId(builder);
	}

	public static void StartIQuestBranchPageId(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemVarName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestBranchPageId(FlatBufferBuilder builder, int questBranchPageId)
	{
		builder.AddInt(1, questBranchPageId, 0);
	}

	public static Offset<IQuestBranchPageId> EndIQuestBranchPageId(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestBranchPageId>(builder.EndTable());
	}

	public IQuestBranchPageIdT UnPack()
	{
		IQuestBranchPageIdT questBranchPageIdT = new IQuestBranchPageIdT();
		UnPackTo(questBranchPageIdT);
		return questBranchPageIdT;
	}

	public void UnPackTo(IQuestBranchPageIdT _o)
	{
		_o.Type = Type;
		_o.QuestBranchPageId = QuestBranchPageId;
	}

	public static Offset<IQuestBranchPageId> Pack(FlatBufferBuilder builder, IQuestBranchPageIdT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestBranchPageId(builder, _o.Type, _o.QuestBranchPageId);
	}
}
