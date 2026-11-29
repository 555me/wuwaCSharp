using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFlowSelectedNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FlowId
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

	public int StateId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IFlowSelectedNode GetRootAsIFlowSelectedNode(ByteBuffer _bb)
	{
		return GetRootAsIFlowSelectedNode(_bb, default);
	}

	public static IFlowSelectedNode GetRootAsIFlowSelectedNode(ByteBuffer _bb, IFlowSelectedNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowSelectedNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFlowSelectedNode> CreateIFlowSelectedNode(FlatBufferBuilder builder, int FlowId = 0, int StateId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStateId(builder, StateId);
		AddFlowId(builder, FlowId);
		AddNullMask(builder, NullMask);
		return EndIFlowSelectedNode(builder);
	}

	public static void StartIFlowSelectedNode(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFlowId(FlatBufferBuilder builder, int flowId)
	{
		builder.AddInt(0, flowId, 0);
	}

	public static void AddStateId(FlatBufferBuilder builder, int stateId)
	{
		builder.AddInt(1, stateId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IFlowSelectedNode> EndIFlowSelectedNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowSelectedNode>(builder.EndTable());
	}

	public IFlowSelectedNodeT UnPack()
	{
		IFlowSelectedNodeT flowSelectedNodeT = new IFlowSelectedNodeT();
		UnPackTo(flowSelectedNodeT);
		return flowSelectedNodeT;
	}

	public void UnPackTo(IFlowSelectedNodeT _o)
	{
		_o.FlowId = FlowId;
		_o.StateId = StateId;
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowSelectedNode> Pack(FlatBufferBuilder builder, IFlowSelectedNodeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFlowSelectedNode(builder, _o.FlowId, _o.StateId, _o.NullMask);
	}
}
