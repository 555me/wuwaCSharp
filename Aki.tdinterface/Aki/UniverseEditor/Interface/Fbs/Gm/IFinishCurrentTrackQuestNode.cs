using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IFinishCurrentTrackQuestNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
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

	public int NodeIndex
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

	public bool IsComplete
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IFinishCurrentTrackQuestNode GetRootAsIFinishCurrentTrackQuestNode(ByteBuffer _bb)
	{
		return GetRootAsIFinishCurrentTrackQuestNode(_bb, default);
	}

	public static IFinishCurrentTrackQuestNode GetRootAsIFinishCurrentTrackQuestNode(ByteBuffer _bb, IFinishCurrentTrackQuestNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishCurrentTrackQuestNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFinishCurrentTrackQuestNode> CreateIFinishCurrentTrackQuestNode(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int NodeId = 0, int NodeIndex = 0, bool IsComplete = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddNodeIndex(builder, NodeIndex);
		AddNodeId(builder, NodeId);
		AddNullMask(builder, NullMask);
		AddIsComplete(builder, IsComplete);
		AddType(builder, Type);
		return EndIFinishCurrentTrackQuestNode(builder);
	}

	public static void StartIFinishCurrentTrackQuestNode(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(1, nodeId, 0);
	}

	public static void AddNodeIndex(FlatBufferBuilder builder, int nodeIndex)
	{
		builder.AddInt(2, nodeIndex, 0);
	}

	public static void AddIsComplete(FlatBufferBuilder builder, bool isComplete)
	{
		builder.AddBool(3, isComplete, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IFinishCurrentTrackQuestNode> EndIFinishCurrentTrackQuestNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishCurrentTrackQuestNode>(builder.EndTable());
	}

	public IFinishCurrentTrackQuestNodeT UnPack()
	{
		IFinishCurrentTrackQuestNodeT finishCurrentTrackQuestNodeT = new IFinishCurrentTrackQuestNodeT();
		UnPackTo(finishCurrentTrackQuestNodeT);
		return finishCurrentTrackQuestNodeT;
	}

	public void UnPackTo(IFinishCurrentTrackQuestNodeT _o)
	{
		_o.Type = Type;
		_o.NodeId = NodeId;
		_o.NodeIndex = NodeIndex;
		_o.IsComplete = IsComplete;
		_o.NullMask = NullMask;
	}

	public static Offset<IFinishCurrentTrackQuestNode> Pack(FlatBufferBuilder builder, IFinishCurrentTrackQuestNodeT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFinishCurrentTrackQuestNode(builder, _o.Type, _o.NodeId, _o.NodeIndex, _o.IsComplete, _o.NullMask);
	}
}
