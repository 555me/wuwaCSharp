using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestFailedCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITimerConfig? Timer
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITimerConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITimeRange? TimeRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanGiveUp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TidGiveUpText
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidGiveUpConfirmText
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsTransferFailure
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsTeamDeathFailure
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsDisconnectFailure
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsNonAiTeamDeathFailure
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLeaveDungeonFailure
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

	public int CheckDungeonFailureLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IRangeLimitingCondition? RangeLimiting
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IRangeLimitingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityDistanceLimitingCondition? EntityDistanceLimiting
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityDistanceLimitingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionEntityAlert? EntityAlert
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionEntityAlert).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionEntityDeath? EntityDeathCondition
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionEntityDeath).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionEntityState? EntityStateCondition
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISneakPlayCondition? SneakPlayCondition
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(ISneakPlayCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionPlayerMotionState? PlayerMotionStateCondition
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionPlayerMotionState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionPlayerMovementMode? PlayerMovementModeCondition
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionPlayerMovementMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICheckDataLayer? CheckDataLayer
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckDataLayer).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFailedTeleport? FailedTeleport
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(IFailedTeleport).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAddTimeConfig? AddTimeConfig
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(IAddTimeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICompareVarConditionInQuestFailed? CompareVar
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(ICompareVarConditionInQuestFailed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRecallFishingBoat? RecallVehicle
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(IRecallFishingBoat).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool SwitchGameDifficulty
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool SwitchHardBattleMode
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IExternalNotifyFailureSurfingActivityGiveUp? ExternalNotifyFailure
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return default(IExternalNotifyFailureSurfingActivityGiveUp).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static IQuestFailedCondition GetRootAsIQuestFailedCondition(ByteBuffer _bb)
	{
		return GetRootAsIQuestFailedCondition(_bb, default);
	}

	public static IQuestFailedCondition GetRootAsIQuestFailedCondition(ByteBuffer _bb, IQuestFailedCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestFailedCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int CheckDungeonFailure(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
