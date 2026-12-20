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
}
