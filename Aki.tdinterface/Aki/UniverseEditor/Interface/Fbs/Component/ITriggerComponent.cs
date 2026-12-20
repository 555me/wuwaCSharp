using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEntityMatch? Match
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MaxTriggerTimes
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

	public int MatchTypeCount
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

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActionsLength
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

	public ITriggerExitConfig? ExitConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggerExitConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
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

	public bool ChangeRoleTrigger
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ClientPrePerformance
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlineDisableTip
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlineAutoExit
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITriggerComponent GetRootAsITriggerComponent(ByteBuffer _bb)
	{
		return GetRootAsITriggerComponent(_bb, default);
	}

	public static ITriggerComponent GetRootAsITriggerComponent(ByteBuffer _bb, ITriggerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
