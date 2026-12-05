using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckNodeStatus : IFlatbufferObject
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

	public ENodeStatusType Status
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ENodeStatusType.NotActive;
			}
			return (ENodeStatusType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckNodeStatus GetRootAsICheckNodeStatus(ByteBuffer _bb)
	{
		return GetRootAsICheckNodeStatus(_bb, default);
	}

	public static ICheckNodeStatus GetRootAsICheckNodeStatus(ByteBuffer _bb, ICheckNodeStatus obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckNodeStatus __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckNodeStatus> CreateICheckNodeStatus(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int NodeId = 0, ENodeStatusType Status = ENodeStatusType.NotActive)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNodeId(builder, NodeId);
		AddStatus(builder, Status);
		AddType(builder, Type);
		return EndICheckNodeStatus(builder);
	}

	public static void StartICheckNodeStatus(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(1, nodeId, 0);
	}

	public static void AddStatus(FlatBufferBuilder builder, ENodeStatusType status)
	{
		builder.AddByte(2, (byte)status, (byte)0);
	}

	public static Offset<ICheckNodeStatus> EndICheckNodeStatus(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckNodeStatus>(builder.EndTable());
	}

	public ICheckNodeStatusT UnPack()
	{
		ICheckNodeStatusT checkNodeStatusT = new ICheckNodeStatusT();
		UnPackTo(checkNodeStatusT);
		return checkNodeStatusT;
	}

	public void UnPackTo(ICheckNodeStatusT _o)
	{
		_o.Type = Type;
		_o.NodeId = NodeId;
		_o.Status = Status;
	}

	public static Offset<ICheckNodeStatus> Pack(FlatBufferBuilder builder, ICheckNodeStatusT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckNodeStatus(builder, _o.Type, _o.NodeId, _o.Status);
	}
}
