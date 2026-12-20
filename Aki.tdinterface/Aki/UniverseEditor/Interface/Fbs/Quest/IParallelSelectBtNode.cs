using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IParallelSelectBtNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBtNode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBtNode.Start;
			}
			return (EBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool _FoldedForTree
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Disabled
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

	public IQuestScheduleConfig? UIConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestScheduleConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInformationViewConfig? InformationView
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IInformationViewConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IInformationBoardConfig? InformationBoard
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IInformationBoardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidQuestAliasName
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

	public string TidQuestAliasDesc
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DungeonId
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

	public bool DisableOnline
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

	public ISaveConfig? SaveConfig
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(ISaveConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IForceClosedRestriction? ForceClosedRestriction
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IForceClosedRestriction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int OccupationsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ILogicNodeOccupation? OccupationConfig
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(ILogicNodeOccupation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableSwitchOccupation
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EBudgetCameraType BudgetCameraType
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return EBudgetCameraType.Role;
			}
			return (EBudgetCameraType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IQuestStatistics? Statistics
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestStatistics).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ETrackViewMode CompositeTrackViewMode
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return ETrackViewMode.All;
			}
			return (ETrackViewMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IQuestRewardConfig? RewardConfig
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestRewardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TSpecialGamePlayConfig SpecialGamePlayConfigType
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return TSpecialGamePlayConfig.NONE;
			}
			return (TSpecialGamePlayConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TEnableSystemConfig EnableSystemType
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return TEnableSystemConfig.NONE;
			}
			return (TEnableSystemConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IWaveConfig? StartWave
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return default(IWaveConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDisableTrackAnim? DisableTrackAnim
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableTrackAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableSwitchGender
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableFocusMode
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DisableSkeletalAnimationCheck
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ILogicProgramSpecialProcess? LogicProgramSpecialProcess
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return default(ILogicProgramSpecialProcess).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestBuffActiveRange? QuestBuffActiveRange
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestBuffActiveRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISunSpiritProcess? SunSpiritProcess
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return default(ISunSpiritProcess).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrackAreaText? ModifyTrackAreaText
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackAreaText).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DisableGlobalTraffic
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IDisableSceneMusic? DisableSceneMusic
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return default(IDisableSceneMusic).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DisableSystemPromptLength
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

	public ITrackCustomBoardOnBtLogicNode? TrackCustomBoard
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return default(ITrackCustomBoardOnBtLogicNode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ChildrenTypeLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ChildrenLength
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EConditionCount Count
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return EConditionCount.All;
			}
			return (EConditionCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPerformanceSetting? PerformanceSetting
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return default(IPerformanceSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static IParallelSelectBtNode GetRootAsIParallelSelectBtNode(ByteBuffer _bb)
	{
		return GetRootAsIParallelSelectBtNode(_bb, default);
	}

	public static IParallelSelectBtNode GetRootAsIParallelSelectBtNode(ByteBuffer _bb, IParallelSelectBtNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IParallelSelectBtNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Occupations(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public TTable? SpecialGamePlayConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEavesdropGamePlayConfig SpecialGamePlayConfigAsIEavesdropGamePlayConfig()
	{
		return this.SpecialGamePlayConfig<IEavesdropGamePlayConfig>().Value;
	}

	public IFirstPersonTurretGamePlayConfig SpecialGamePlayConfigAsIFirstPersonTurretGamePlayConfig()
	{
		return this.SpecialGamePlayConfig<IFirstPersonTurretGamePlayConfig>().Value;
	}

	public IFreezeOnSightGamePlayConfig SpecialGamePlayConfigAsIFreezeOnSightGamePlayConfig()
	{
		return this.SpecialGamePlayConfig<IFreezeOnSightGamePlayConfig>().Value;
	}

	public IStalkingGamePlayConfig SpecialGamePlayConfigAsIStalkingGamePlayConfig()
	{
		return this.SpecialGamePlayConfig<IStalkingGamePlayConfig>().Value;
	}

	public ISurfingActivityGamePlayConfig SpecialGamePlayConfigAsISurfingActivityGamePlayConfig()
	{
		return this.SpecialGamePlayConfig<ISurfingActivityGamePlayConfig>().Value;
	}

	public TTable? EnableSystem<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFlagChallengeSystemConfig EnableSystemAsIFlagChallengeSystemConfig()
	{
		return this.EnableSystem<IFlagChallengeSystemConfig>().Value;
	}

	public IFlipperSystemConfig EnableSystemAsIFlipperSystemConfig()
	{
		return this.EnableSystem<IFlipperSystemConfig>().Value;
	}

	public IGameDifficultySystemConfig EnableSystemAsIGameDifficultySystemConfig()
	{
		return this.EnableSystem<IGameDifficultySystemConfig>().Value;
	}

	public IGradingSystemConfig EnableSystemAsIGradingSystemConfig()
	{
		return this.EnableSystem<IGradingSystemConfig>().Value;
	}

	public IKuroSimpleCombatKillMonsterSystemConfig EnableSystemAsIKuroSimpleCombatKillMonsterSystemConfig()
	{
		return this.EnableSystem<IKuroSimpleCombatKillMonsterSystemConfig>().Value;
	}

	public IKurotatoSystemConfig EnableSystemAsIKurotatoSystemConfig()
	{
		return this.EnableSystem<IKurotatoSystemConfig>().Value;
	}

	public ILinkSystemConfig EnableSystemAsILinkSystemConfig()
	{
		return this.EnableSystem<ILinkSystemConfig>().Value;
	}

	public IMotorFightSystemConfig EnableSystemAsIMotorFightSystemConfig()
	{
		return this.EnableSystem<IMotorFightSystemConfig>().Value;
	}

	public IMotorRacingSystemConfig EnableSystemAsIMotorRacingSystemConfig()
	{
		return this.EnableSystem<IMotorRacingSystemConfig>().Value;
	}

	public INightmareSettlementSystemConfig EnableSystemAsINightmareSettlementSystemConfig()
	{
		return this.EnableSystem<INightmareSettlementSystemConfig>().Value;
	}

	public IRogueTowerTrialSystemConfig EnableSystemAsIRogueTowerTrialSystemConfig()
	{
		return this.EnableSystem<IRogueTowerTrialSystemConfig>().Value;
	}

	public IRoleTowerSystemConfig EnableSystemAsIRoleTowerSystemConfig()
	{
		return this.EnableSystem<IRoleTowerSystemConfig>().Value;
	}

	public ISurvivorsRougeSystemConfig EnableSystemAsISurvivorsRougeSystemConfig()
	{
		return this.EnableSystem<ISurvivorsRougeSystemConfig>().Value;
	}

	public ITrapDefenseSystemConfig EnableSystemAsITrapDefenseSystemConfig()
	{
		return this.EnableSystem<ITrapDefenseSystemConfig>().Value;
	}

	public IAreaNameSystemPrompt? DisableSystemPrompt(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return null;
		}
		return default(IAreaNameSystemPrompt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TBtNode ChildrenType(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return TBtNode.NONE;
		}
		return (TBtNode)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Children<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(84);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
