using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGoToNode : IFlatbufferObject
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

	public EGoToNodeTreeType TreeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGoToNodeTreeType.None;
			}
			return (EGoToNodeTreeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TreeId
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

	public int NodeId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGoToNode GetRootAsIGoToNode(ByteBuffer _bb)
	{
		return GetRootAsIGoToNode(_bb, default);
	}

	public static IGoToNode GetRootAsIGoToNode(ByteBuffer _bb, IGoToNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGoToNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGoToNode> CreateIGoToNode(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, EGoToNodeTreeType TreeType = EGoToNodeTreeType.None, int TreeId = 0, int NodeId = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddNodeId(builder, NodeId);
		AddTreeId(builder, TreeId);
		AddTreeType(builder, TreeType);
		AddType(builder, Type);
		return EndIGoToNode(builder);
	}

	public static void StartIGoToNode(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTreeType(FlatBufferBuilder builder, EGoToNodeTreeType treeType)
	{
		builder.AddByte(1, (byte)treeType, (byte)0);
	}

	public static void AddTreeId(FlatBufferBuilder builder, int treeId)
	{
		builder.AddInt(2, treeId, 0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(3, nodeId, 0);
	}

	public static Offset<IGoToNode> EndIGoToNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGoToNode>(builder.EndTable());
	}

	public IGoToNodeT UnPack()
	{
		IGoToNodeT goToNodeT = new IGoToNodeT();
		UnPackTo(goToNodeT);
		return goToNodeT;
	}

	public void UnPackTo(IGoToNodeT _o)
	{
		_o.Type = Type;
		_o.TreeType = TreeType;
		_o.TreeId = TreeId;
		_o.NodeId = NodeId;
	}

	public static Offset<IGoToNode> Pack(FlatBufferBuilder builder, IGoToNodeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGoToNode(builder, _o.Type, _o.TreeType, _o.TreeId, _o.NodeId);
	}
}
