using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ObjType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ChildrenLength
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

	public int ReferenceLength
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

	public int WeakReferenceLength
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

	public int Id
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Key
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ELevelPlayType Type
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ELevelPlayType.SilentArea;
			}
			return (ELevelPlayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDecisionBtType DecisionBtType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EDecisionBtType.Bvb;
			}
			return (EDecisionBtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BindSystemsLength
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

	public string TidName
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LevelId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PackId
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InstanceId
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsOnlineStandalone
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SpecifiedOnlineStandaloneParentUidsLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ELevelPlayOnlineType OnlineType
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return ELevelPlayOnlineType.Local;
			}
			return (ELevelPlayOnlineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string InternalDest
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int LevelAdditiveId
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LevelAiTeamLevelId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ILevelPlayZaxis? LevelPlayZaxis
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayZaxis).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelPlayEntityId
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EnterRadius
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LeaveRadius
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool DelayRefresh
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DelayDestroy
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

	public bool NotAllowHidedByGroup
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

	public bool AutoRestoreTreeAddedPlayerBuff
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EnterInRangeActionsLength
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LevelPlayCloseActionsLength
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ILevelPlayMark? LevelPlayMark
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayMark).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayTrack? LevelPlayTrack
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayTrack).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLevelPlayReward LevelPlayRewardConfigType
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return TLevelPlayReward.NONE;
			}
			return (TLevelPlayReward)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TLevelPlayRefresh LevelPlayRefreshConfigType
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return TLevelPlayRefresh.NONE;
			}
			return (TLevelPlayRefresh)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ILevelPlayOpenCondition? LevelPlayOpenCondition
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayOpenCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayActive? LevelPlayActive
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayActive).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelPlayOpenActionsLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EscActionsAfterDungeonCompletionLength
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExploratoryDegree
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ILevelPlayExploratoryConfig? ExploratoryConfig
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayExploratoryConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ReferenceAllEntityLength
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IBehaviorTree? Tree
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return default(IBehaviorTree).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CustomIcon
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CustomTrackUiIcon
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IRangeAbsorbPhantom? RangeAbsorbPhantom
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return null;
			}
			return default(IRangeAbsorbPhantom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRewardConfig? RewardConfig
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return default(IRewardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsTrackOnlyWhenQuestBind
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ILevelPlayRecallConfig? RecallConfig
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRecallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityRefSearchProp? _EntityRefSearch
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityRefSearchProp).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int _HighlightDataPathsLength
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string _FocusDataPath
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static ILevelPlay GetRootAsILevelPlay(ByteBuffer _bb)
	{
		return GetRootAsILevelPlay(_bb, default);
	}

	public static ILevelPlay GetRootAsILevelPlay(ByteBuffer _bb, ILevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Children(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Reference(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string WeakReference(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public ESystemModuleName BindSystems(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return ESystemModuleName.Common;
		}
		return (ESystemModuleName)__p.bb.Get(__p.__vector(num) + j);
	}

	public string SpecifiedOnlineStandaloneParentUids(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IActionInfo? EnterInRangeActions(int j)
	{
		int num = __p.__offset(58);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LevelPlayCloseActions(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? LevelPlayRewardConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAutomaticRewardParam LevelPlayRewardConfigAsIAutomaticRewardParam()
	{
		return this.LevelPlayRewardConfig<IAutomaticRewardParam>().Value;
	}

	public IInteractRewardParam LevelPlayRewardConfigAsIInteractRewardParam()
	{
		return this.LevelPlayRewardConfig<IInteractRewardParam>().Value;
	}

	public INoneRewardParam LevelPlayRewardConfigAsINoneRewardParam()
	{
		return this.LevelPlayRewardConfig<INoneRewardParam>().Value;
	}

	public IVariableRewardParam LevelPlayRewardConfigAsIVariableRewardParam()
	{
		return this.LevelPlayRewardConfig<IVariableRewardParam>().Value;
	}

	public TTable? LevelPlayRefreshConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChildDestroyOrAwardedRefresh LevelPlayRefreshConfigAsIChildDestroyOrAwardedRefresh()
	{
		return this.LevelPlayRefreshConfig<IChildDestroyOrAwardedRefresh>().Value;
	}

	public IChildDestroyRefresh LevelPlayRefreshConfigAsIChildDestroyRefresh()
	{
		return this.LevelPlayRefreshConfig<IChildDestroyRefresh>().Value;
	}

	public ICompletedRefresh LevelPlayRefreshConfigAsICompletedRefresh()
	{
		return this.LevelPlayRefreshConfig<ICompletedRefresh>().Value;
	}

	public ICustomOnlineRefresh LevelPlayRefreshConfigAsICustomOnlineRefresh()
	{
		return this.LevelPlayRefreshConfig<ICustomOnlineRefresh>().Value;
	}

	public ICustomRefresh LevelPlayRefreshConfigAsICustomRefresh()
	{
		return this.LevelPlayRefreshConfig<ICustomRefresh>().Value;
	}

	public IFixedDateTimeRefresh LevelPlayRefreshConfigAsIFixedDateTimeRefresh()
	{
		return this.LevelPlayRefreshConfig<IFixedDateTimeRefresh>().Value;
	}

	public INoneRefresh LevelPlayRefreshConfigAsINoneRefresh()
	{
		return this.LevelPlayRefreshConfig<INoneRefresh>().Value;
	}

	public IActionInfo? LevelPlayOpenActions(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? EscActionsAfterDungeonCompletion(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ReferenceAllEntity(int j)
	{
		int num = __p.__offset(86);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public string _HighlightDataPaths(int j)
	{
		int num = __p.__offset(106);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
