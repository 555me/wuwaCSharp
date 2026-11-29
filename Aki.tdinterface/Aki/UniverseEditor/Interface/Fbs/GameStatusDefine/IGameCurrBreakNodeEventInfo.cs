using Aki.UniverseEditor.Interface.Fbs.Quest;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IGameCurrBreakNodeEventInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public long BtConfigId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public TBehaviorTreeType BtEditorType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TBehaviorTreeType.BehaviorTreeFragment;
			}
			return (TBehaviorTreeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int NodeId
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

	public ENodeBreakMoment BreakMoment
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ENodeBreakMoment.Null;
			}
			return (ENodeBreakMoment)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGameCurrBreakNodeEventInfo GetRootAsIGameCurrBreakNodeEventInfo(ByteBuffer _bb)
	{
		return GetRootAsIGameCurrBreakNodeEventInfo(_bb, default);
	}

	public static IGameCurrBreakNodeEventInfo GetRootAsIGameCurrBreakNodeEventInfo(ByteBuffer _bb, IGameCurrBreakNodeEventInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameCurrBreakNodeEventInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGameCurrBreakNodeEventInfo> CreateIGameCurrBreakNodeEventInfo(FlatBufferBuilder builder, long BtConfigId = 0L, TBehaviorTreeType BtEditorType = TBehaviorTreeType.BehaviorTreeFragment, int NodeId = 0, ENodeBreakMoment BreakMoment = ENodeBreakMoment.Null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBtConfigId(builder, BtConfigId);
		AddNodeId(builder, NodeId);
		AddBreakMoment(builder, BreakMoment);
		AddBtEditorType(builder, BtEditorType);
		return EndIGameCurrBreakNodeEventInfo(builder);
	}

	public static void StartIGameCurrBreakNodeEventInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddBtConfigId(FlatBufferBuilder builder, long btConfigId)
	{
		builder.AddLong(0, btConfigId, 0L);
	}

	public static void AddBtEditorType(FlatBufferBuilder builder, TBehaviorTreeType btEditorType)
	{
		builder.AddByte(1, (byte)btEditorType, (byte)0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(2, nodeId, 0);
	}

	public static void AddBreakMoment(FlatBufferBuilder builder, ENodeBreakMoment breakMoment)
	{
		builder.AddByte(3, (byte)breakMoment, (byte)0);
	}

	public static Offset<IGameCurrBreakNodeEventInfo> EndIGameCurrBreakNodeEventInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGameCurrBreakNodeEventInfo>(builder.EndTable());
	}

	public IGameCurrBreakNodeEventInfoT UnPack()
	{
		IGameCurrBreakNodeEventInfoT gameCurrBreakNodeEventInfoT = new IGameCurrBreakNodeEventInfoT();
		UnPackTo(gameCurrBreakNodeEventInfoT);
		return gameCurrBreakNodeEventInfoT;
	}

	public void UnPackTo(IGameCurrBreakNodeEventInfoT _o)
	{
		_o.BtConfigId = BtConfigId;
		_o.BtEditorType = BtEditorType;
		_o.NodeId = NodeId;
		_o.BreakMoment = BreakMoment;
	}

	public static Offset<IGameCurrBreakNodeEventInfo> Pack(FlatBufferBuilder builder, IGameCurrBreakNodeEventInfoT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGameCurrBreakNodeEventInfo(builder, _o.BtConfigId, _o.BtEditorType, _o.NodeId, _o.BreakMoment);
	}
}
