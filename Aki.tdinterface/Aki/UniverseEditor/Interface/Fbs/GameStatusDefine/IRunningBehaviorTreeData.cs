using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningBehaviorTreeData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IRunningQuests? Quest
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IRunningQuests).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelPlaysLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FinishedQuestsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FinishedLevelPlaysLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GlobalVarsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TriggerBreakNodesLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HideRangeInfosLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string HideGroupInfo
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int FlowInfosLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRunningBehaviorTreeData GetRootAsIRunningBehaviorTreeData(ByteBuffer _bb)
	{
		return GetRootAsIRunningBehaviorTreeData(_bb, default);
	}

	public static IRunningBehaviorTreeData GetRootAsIRunningBehaviorTreeData(ByteBuffer _bb, IRunningBehaviorTreeData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningBehaviorTreeData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRunningTree? LevelPlays(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRunningTree).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int FinishedQuests(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public int FinishedLevelPlays(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Record_String_String? GlobalVars(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_String).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IGameCurrBreakNodeEventInfo? TriggerBreakNodes(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IGameCurrBreakNodeEventInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IHideRangeInfo? HideRangeInfos(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IHideRangeInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_String_IRunningFlowInfo? FlowInfos(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_IRunningFlowInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
