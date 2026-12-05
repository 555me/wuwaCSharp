using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICompleteChildQuest : IFlatbufferObject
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

	public int NodeId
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

	public static ICompleteChildQuest GetRootAsICompleteChildQuest(ByteBuffer _bb)
	{
		return GetRootAsICompleteChildQuest(_bb, default);
	}

	public static ICompleteChildQuest GetRootAsICompleteChildQuest(ByteBuffer _bb, ICompleteChildQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompleteChildQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompleteChildQuest> CreateICompleteChildQuest(FlatBufferBuilder builder, int QuestId = 0, int NodeId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNodeId(builder, NodeId);
		AddQuestId(builder, QuestId);
		return EndICompleteChildQuest(builder);
	}

	public static void StartICompleteChildQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(0, questId, 0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(1, nodeId, 0);
	}

	public static Offset<ICompleteChildQuest> EndICompleteChildQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompleteChildQuest>(builder.EndTable());
	}

	public ICompleteChildQuestT UnPack()
	{
		ICompleteChildQuestT completeChildQuestT = new ICompleteChildQuestT();
		UnPackTo(completeChildQuestT);
		return completeChildQuestT;
	}

	public void UnPackTo(ICompleteChildQuestT _o)
	{
		_o.QuestId = QuestId;
		_o.NodeId = NodeId;
	}

	public static Offset<ICompleteChildQuest> Pack(FlatBufferBuilder builder, ICompleteChildQuestT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompleteChildQuest(builder, _o.QuestId, _o.NodeId);
	}
}
