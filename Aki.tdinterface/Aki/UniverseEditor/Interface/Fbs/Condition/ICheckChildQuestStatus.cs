using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckChildQuestStatus : IFlatbufferObject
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

	public EQuestNodeStatusType Status
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EQuestNodeStatusType.CqnsNotActive;
			}
			return (EQuestNodeStatusType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckChildQuestStatus GetRootAsICheckChildQuestStatus(ByteBuffer _bb)
	{
		return GetRootAsICheckChildQuestStatus(_bb, default);
	}

	public static ICheckChildQuestStatus GetRootAsICheckChildQuestStatus(ByteBuffer _bb, ICheckChildQuestStatus obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckChildQuestStatus __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckChildQuestStatus> CreateICheckChildQuestStatus(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int NodeId = 0, EQuestNodeStatusType Status = EQuestNodeStatusType.CqnsNotActive)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNodeId(builder, NodeId);
		AddStatus(builder, Status);
		AddType(builder, Type);
		return EndICheckChildQuestStatus(builder);
	}

	public static void StartICheckChildQuestStatus(FlatBufferBuilder builder)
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

	public static void AddStatus(FlatBufferBuilder builder, EQuestNodeStatusType status)
	{
		builder.AddByte(2, (byte)status, (byte)0);
	}

	public static Offset<ICheckChildQuestStatus> EndICheckChildQuestStatus(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckChildQuestStatus>(builder.EndTable());
	}

	public ICheckChildQuestStatusT UnPack()
	{
		ICheckChildQuestStatusT checkChildQuestStatusT = new ICheckChildQuestStatusT();
		UnPackTo(checkChildQuestStatusT);
		return checkChildQuestStatusT;
	}

	public void UnPackTo(ICheckChildQuestStatusT _o)
	{
		_o.Type = Type;
		_o.NodeId = NodeId;
		_o.Status = Status;
	}

	public static Offset<ICheckChildQuestStatus> Pack(FlatBufferBuilder builder, ICheckChildQuestStatusT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckChildQuestStatus(builder, _o.Type, _o.NodeId, _o.Status);
	}
}
