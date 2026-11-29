using System;
using System.Collections.Generic;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTidQuestAliasNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTidQuestAliasNameArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public Span<byte> GetTidQuestAliasDescBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTidQuestAliasDescArray()
	{
		return __p.__vector_as_array<byte>(24);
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

	public TTable? EnableSystem<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDarkTideSystemConfig EnableSystemAsIDarkTideSystemConfig()
	{
		return this.EnableSystem<IDarkTideSystemConfig>().Value;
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

	public Span<TBtNode> GetChildrenTypeBytes()
	{
		return __p.__vector_as_span<TBtNode>(82, 1);
	}

	public TBtNode[] GetChildrenTypeArray()
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TBtNode[] array = new TBtNode[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TBtNode)__p.bb.Get(num2 + i);
		}
		return array;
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

	public static Offset<IParallelSelectBtNode> CreateIParallelSelectBtNode(FlatBufferBuilder builder, EBtNode Type = EBtNode.Start, int Id = 0, StringOffset DescOffset = default(StringOffset), Offset<IFixProcessor> FixProcessorOffset = default(Offset<IFixProcessor>), bool _foldedForTree = false, bool Disabled = false, Offset<IQuestScheduleConfig> UIConfigOffset = default(Offset<IQuestScheduleConfig>), Offset<IInformationViewConfig> InformationViewOffset = default(Offset<IInformationViewConfig>), Offset<IInformationBoardConfig> InformationBoardOffset = default(Offset<IInformationBoardConfig>), StringOffset TidQuestAliasNameOffset = default(StringOffset), StringOffset TidQuestAliasDescOffset = default(StringOffset), int DungeonId = 0, bool DisableOnline = false, Offset<ISaveConfig> SaveConfigOffset = default(Offset<ISaveConfig>), Offset<IForceClosedRestriction> ForceClosedRestrictionOffset = default(Offset<IForceClosedRestriction>), VectorOffset OccupationsOffset = default(VectorOffset), Offset<ILogicNodeOccupation> OccupationConfigOffset = default(Offset<ILogicNodeOccupation>), bool DisableSwitchOccupation = false, EBudgetCameraType BudgetCameraType = EBudgetCameraType.Role, Offset<IQuestStatistics> StatisticsOffset = default(Offset<IQuestStatistics>), ETrackViewMode CompositeTrackViewMode = ETrackViewMode.All, Offset<IQuestRewardConfig> RewardConfigOffset = default(Offset<IQuestRewardConfig>), TSpecialGamePlayConfig SpecialGamePlayConfig_type = TSpecialGamePlayConfig.NONE, int SpecialGamePlayConfigOffset = 0, TEnableSystemConfig EnableSystem_type = TEnableSystemConfig.NONE, int EnableSystemOffset = 0, Offset<IWaveConfig> StartWaveOffset = default(Offset<IWaveConfig>), Offset<IDisableTrackAnim> DisableTrackAnimOffset = default(Offset<IDisableTrackAnim>), bool DisableSwitchGender = false, bool DisableFocusMode = false, bool DisableSkeletalAnimationCheck = false, Offset<ILogicProgramSpecialProcess> LogicProgramSpecialProcessOffset = default(Offset<ILogicProgramSpecialProcess>), Offset<IQuestBuffActiveRange> QuestBuffActiveRangeOffset = default(Offset<IQuestBuffActiveRange>), Offset<ISunSpiritProcess> SunSpiritProcessOffset = default(Offset<ISunSpiritProcess>), Offset<ITrackAreaText> ModifyTrackAreaTextOffset = default(Offset<ITrackAreaText>), bool DisableGlobalTraffic = false, Offset<IDisableSceneMusic> DisableSceneMusicOffset = default(Offset<IDisableSceneMusic>), VectorOffset DisableSystemPromptOffset = default(VectorOffset), Offset<ITrackCustomBoardOnBtLogicNode> TrackCustomBoardOffset = default(Offset<ITrackCustomBoardOnBtLogicNode>), VectorOffset Children_typeOffset = default(VectorOffset), VectorOffset ChildrenOffset = default(VectorOffset), EConditionCount Count = EConditionCount.All, Offset<IPerformanceSetting> PerformanceSettingOffset = default(Offset<IPerformanceSetting>), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(44);
		AddPerformanceSetting(builder, PerformanceSettingOffset);
		AddChildren(builder, ChildrenOffset);
		AddChildrenType(builder, Children_typeOffset);
		AddTrackCustomBoard(builder, TrackCustomBoardOffset);
		AddDisableSystemPrompt(builder, DisableSystemPromptOffset);
		AddDisableSceneMusic(builder, DisableSceneMusicOffset);
		AddModifyTrackAreaText(builder, ModifyTrackAreaTextOffset);
		AddSunSpiritProcess(builder, SunSpiritProcessOffset);
		AddQuestBuffActiveRange(builder, QuestBuffActiveRangeOffset);
		AddLogicProgramSpecialProcess(builder, LogicProgramSpecialProcessOffset);
		AddDisableTrackAnim(builder, DisableTrackAnimOffset);
		AddStartWave(builder, StartWaveOffset);
		AddEnableSystem(builder, EnableSystemOffset);
		AddSpecialGamePlayConfig(builder, SpecialGamePlayConfigOffset);
		AddRewardConfig(builder, RewardConfigOffset);
		AddStatistics(builder, StatisticsOffset);
		AddOccupationConfig(builder, OccupationConfigOffset);
		AddOccupations(builder, OccupationsOffset);
		AddForceClosedRestriction(builder, ForceClosedRestrictionOffset);
		AddSaveConfig(builder, SaveConfigOffset);
		AddDungeonId(builder, DungeonId);
		AddTidQuestAliasDesc(builder, TidQuestAliasDescOffset);
		AddTidQuestAliasName(builder, TidQuestAliasNameOffset);
		AddInformationBoard(builder, InformationBoardOffset);
		AddInformationView(builder, InformationViewOffset);
		AddUIConfig(builder, UIConfigOffset);
		AddFixProcessor(builder, FixProcessorOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		AddCount(builder, Count);
		AddDisableGlobalTraffic(builder, DisableGlobalTraffic);
		AddDisableSkeletalAnimationCheck(builder, DisableSkeletalAnimationCheck);
		AddDisableFocusMode(builder, DisableFocusMode);
		AddDisableSwitchGender(builder, DisableSwitchGender);
		AddEnableSystemType(builder, EnableSystem_type);
		AddSpecialGamePlayConfigType(builder, SpecialGamePlayConfig_type);
		AddCompositeTrackViewMode(builder, CompositeTrackViewMode);
		AddBudgetCameraType(builder, BudgetCameraType);
		AddDisableSwitchOccupation(builder, DisableSwitchOccupation);
		AddDisableOnline(builder, DisableOnline);
		AddDisabled(builder, Disabled);
		Add_FoldedForTree(builder, _foldedForTree);
		AddType(builder, Type);
		return EndIParallelSelectBtNode(builder);
	}

	public static void StartIParallelSelectBtNode(FlatBufferBuilder builder)
	{
		builder.StartTable(44);
	}

	public static void AddType(FlatBufferBuilder builder, EBtNode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, descOffset.Value, 0);
	}

	public static void AddFixProcessor(FlatBufferBuilder builder, Offset<IFixProcessor> fixProcessorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fixProcessorOffset.Value, 0);
	}

	public static void Add_FoldedForTree(FlatBufferBuilder builder, bool _FoldedForTree)
	{
		builder.AddBool(4, _FoldedForTree, false);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(5, disabled, false);
	}

	public static void AddUIConfig(FlatBufferBuilder builder, Offset<IQuestScheduleConfig> uIConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, uIConfigOffset.Value, 0);
	}

	public static void AddInformationView(FlatBufferBuilder builder, Offset<IInformationViewConfig> informationViewOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, informationViewOffset.Value, 0);
	}

	public static void AddInformationBoard(FlatBufferBuilder builder, Offset<IInformationBoardConfig> informationBoardOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, informationBoardOffset.Value, 0);
	}

	public static void AddTidQuestAliasName(FlatBufferBuilder builder, StringOffset tidQuestAliasNameOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, tidQuestAliasNameOffset.Value, 0);
	}

	public static void AddTidQuestAliasDesc(FlatBufferBuilder builder, StringOffset tidQuestAliasDescOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, tidQuestAliasDescOffset.Value, 0);
	}

	public static void AddDungeonId(FlatBufferBuilder builder, int dungeonId)
	{
		builder.AddInt(11, dungeonId, 0);
	}

	public static void AddDisableOnline(FlatBufferBuilder builder, bool disableOnline)
	{
		builder.AddBool(12, disableOnline, false);
	}

	public static void AddSaveConfig(FlatBufferBuilder builder, Offset<ISaveConfig> saveConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, saveConfigOffset.Value, 0);
	}

	public static void AddForceClosedRestriction(FlatBufferBuilder builder, Offset<IForceClosedRestriction> forceClosedRestrictionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, forceClosedRestrictionOffset.Value, 0);
	}

	public static void AddOccupations(FlatBufferBuilder builder, VectorOffset occupationsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, occupationsOffset.Value, 0);
	}

	public static VectorOffset CreateOccupationsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOccupationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOccupationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOccupationConfig(FlatBufferBuilder builder, Offset<ILogicNodeOccupation> occupationConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, occupationConfigOffset.Value, 0);
	}

	public static void AddDisableSwitchOccupation(FlatBufferBuilder builder, bool disableSwitchOccupation)
	{
		builder.AddBool(17, disableSwitchOccupation, false);
	}

	public static void AddBudgetCameraType(FlatBufferBuilder builder, EBudgetCameraType budgetCameraType)
	{
		builder.AddByte(18, (byte)budgetCameraType, (byte)0);
	}

	public static void AddStatistics(FlatBufferBuilder builder, Offset<IQuestStatistics> statisticsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(19, statisticsOffset.Value, 0);
	}

	public static void AddCompositeTrackViewMode(FlatBufferBuilder builder, ETrackViewMode compositeTrackViewMode)
	{
		builder.AddByte(20, (byte)compositeTrackViewMode, (byte)0);
	}

	public static void AddRewardConfig(FlatBufferBuilder builder, Offset<IQuestRewardConfig> rewardConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, rewardConfigOffset.Value, 0);
	}

	public static void AddSpecialGamePlayConfigType(FlatBufferBuilder builder, TSpecialGamePlayConfig specialGamePlayConfigType)
	{
		builder.AddByte(22, (byte)specialGamePlayConfigType, (byte)0);
	}

	public static void AddSpecialGamePlayConfig(FlatBufferBuilder builder, int specialGamePlayConfigOffset)
	{
		builder.AddOffset(23, specialGamePlayConfigOffset, 0);
	}

	public static void AddEnableSystemType(FlatBufferBuilder builder, TEnableSystemConfig enableSystemType)
	{
		builder.AddByte(24, (byte)enableSystemType, (byte)0);
	}

	public static void AddEnableSystem(FlatBufferBuilder builder, int enableSystemOffset)
	{
		builder.AddOffset(25, enableSystemOffset, 0);
	}

	public static void AddStartWave(FlatBufferBuilder builder, Offset<IWaveConfig> startWaveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(26, startWaveOffset.Value, 0);
	}

	public static void AddDisableTrackAnim(FlatBufferBuilder builder, Offset<IDisableTrackAnim> disableTrackAnimOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(27, disableTrackAnimOffset.Value, 0);
	}

	public static void AddDisableSwitchGender(FlatBufferBuilder builder, bool disableSwitchGender)
	{
		builder.AddBool(28, disableSwitchGender, false);
	}

	public static void AddDisableFocusMode(FlatBufferBuilder builder, bool disableFocusMode)
	{
		builder.AddBool(29, disableFocusMode, false);
	}

	public static void AddDisableSkeletalAnimationCheck(FlatBufferBuilder builder, bool disableSkeletalAnimationCheck)
	{
		builder.AddBool(30, disableSkeletalAnimationCheck, false);
	}

	public static void AddLogicProgramSpecialProcess(FlatBufferBuilder builder, Offset<ILogicProgramSpecialProcess> logicProgramSpecialProcessOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, logicProgramSpecialProcessOffset.Value, 0);
	}

	public static void AddQuestBuffActiveRange(FlatBufferBuilder builder, Offset<IQuestBuffActiveRange> questBuffActiveRangeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(32, questBuffActiveRangeOffset.Value, 0);
	}

	public static void AddSunSpiritProcess(FlatBufferBuilder builder, Offset<ISunSpiritProcess> sunSpiritProcessOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, sunSpiritProcessOffset.Value, 0);
	}

	public static void AddModifyTrackAreaText(FlatBufferBuilder builder, Offset<ITrackAreaText> modifyTrackAreaTextOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(34, modifyTrackAreaTextOffset.Value, 0);
	}

	public static void AddDisableGlobalTraffic(FlatBufferBuilder builder, bool disableGlobalTraffic)
	{
		builder.AddBool(35, disableGlobalTraffic, false);
	}

	public static void AddDisableSceneMusic(FlatBufferBuilder builder, Offset<IDisableSceneMusic> disableSceneMusicOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(36, disableSceneMusicOffset.Value, 0);
	}

	public static void AddDisableSystemPrompt(FlatBufferBuilder builder, VectorOffset disableSystemPromptOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(37, disableSystemPromptOffset.Value, 0);
	}

	public static VectorOffset CreateDisableSystemPromptVector(FlatBufferBuilder builder, Offset<IAreaNameSystemPrompt>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableSystemPromptVectorBlock(FlatBufferBuilder builder, Offset<IAreaNameSystemPrompt>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAreaNameSystemPrompt>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableSystemPromptVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAreaNameSystemPrompt>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAreaNameSystemPrompt>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDisableSystemPromptVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAreaNameSystemPrompt>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDisableSystemPromptVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTrackCustomBoard(FlatBufferBuilder builder, Offset<ITrackCustomBoardOnBtLogicNode> trackCustomBoardOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(38, trackCustomBoardOffset.Value, 0);
	}

	public static void AddChildrenType(FlatBufferBuilder builder, VectorOffset childrenTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(39, childrenTypeOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenTypeVector(FlatBufferBuilder builder, TBtNode[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, TBtNode[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TBtNode>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TBtNode> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TBtNode>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TBtNode>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddChildren(FlatBufferBuilder builder, VectorOffset childrenOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(40, childrenOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCount(FlatBufferBuilder builder, EConditionCount count)
	{
		builder.AddByte(41, (byte)count, (byte)0);
	}

	public static void AddPerformanceSetting(FlatBufferBuilder builder, Offset<IPerformanceSetting> performanceSettingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(42, performanceSettingOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(43, nullMask, (ushort)0);
	}

	public static Offset<IParallelSelectBtNode> EndIParallelSelectBtNode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IParallelSelectBtNode>(builder.EndTable());
	}

	public IParallelSelectBtNodeT UnPack()
	{
		IParallelSelectBtNodeT parallelSelectBtNodeT = new IParallelSelectBtNodeT();
		UnPackTo(parallelSelectBtNodeT);
		return parallelSelectBtNodeT;
	}

	public void UnPackTo(IParallelSelectBtNodeT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Desc = Desc;
		_o.FixProcessor = (FixProcessor.HasValue ? FixProcessor.Value.UnPack() : null);
		_o._FoldedForTree = _FoldedForTree;
		_o.Disabled = Disabled;
		_o.UIConfig = (UIConfig.HasValue ? UIConfig.Value.UnPack() : null);
		_o.InformationView = (InformationView.HasValue ? InformationView.Value.UnPack() : null);
		_o.InformationBoard = (InformationBoard.HasValue ? InformationBoard.Value.UnPack() : null);
		_o.TidQuestAliasName = TidQuestAliasName;
		_o.TidQuestAliasDesc = TidQuestAliasDesc;
		_o.DungeonId = DungeonId;
		_o.DisableOnline = DisableOnline;
		_o.SaveConfig = (SaveConfig.HasValue ? SaveConfig.Value.UnPack() : null);
		_o.ForceClosedRestriction = (ForceClosedRestriction.HasValue ? ForceClosedRestriction.Value.UnPack() : null);
		_o.Occupations = new List<string>();
		for (int i = 0; i < OccupationsLength; i++)
		{
			_o.Occupations.Add(Occupations(i));
		}
		_o.OccupationConfig = (OccupationConfig.HasValue ? OccupationConfig.Value.UnPack() : null);
		_o.DisableSwitchOccupation = DisableSwitchOccupation;
		_o.BudgetCameraType = BudgetCameraType;
		_o.Statistics = (Statistics.HasValue ? Statistics.Value.UnPack() : null);
		_o.CompositeTrackViewMode = CompositeTrackViewMode;
		_o.RewardConfig = (RewardConfig.HasValue ? RewardConfig.Value.UnPack() : null);
		_o.SpecialGamePlayConfig = new TSpecialGamePlayConfigUnion();
		_o.SpecialGamePlayConfig.Type = SpecialGamePlayConfigType;
		switch (SpecialGamePlayConfigType)
		{
		case TSpecialGamePlayConfig.IEavesdropGamePlayConfig:
			_o.SpecialGamePlayConfig.Value = (this.SpecialGamePlayConfig<IEavesdropGamePlayConfig>().HasValue ? this.SpecialGamePlayConfig<IEavesdropGamePlayConfig>().Value.UnPack() : null);
			break;
		case TSpecialGamePlayConfig.IFirstPersonTurretGamePlayConfig:
			_o.SpecialGamePlayConfig.Value = (this.SpecialGamePlayConfig<IFirstPersonTurretGamePlayConfig>().HasValue ? this.SpecialGamePlayConfig<IFirstPersonTurretGamePlayConfig>().Value.UnPack() : null);
			break;
		case TSpecialGamePlayConfig.IFreezeOnSightGamePlayConfig:
			_o.SpecialGamePlayConfig.Value = (this.SpecialGamePlayConfig<IFreezeOnSightGamePlayConfig>().HasValue ? this.SpecialGamePlayConfig<IFreezeOnSightGamePlayConfig>().Value.UnPack() : null);
			break;
		case TSpecialGamePlayConfig.IStalkingGamePlayConfig:
			_o.SpecialGamePlayConfig.Value = (this.SpecialGamePlayConfig<IStalkingGamePlayConfig>().HasValue ? this.SpecialGamePlayConfig<IStalkingGamePlayConfig>().Value.UnPack() : null);
			break;
		}
		_o.EnableSystem = new TEnableSystemConfigUnion();
		_o.EnableSystem.Type = EnableSystemType;
		switch (EnableSystemType)
		{
		case TEnableSystemConfig.IDarkTideSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IDarkTideSystemConfig>().HasValue ? this.EnableSystem<IDarkTideSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IFlagChallengeSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IFlagChallengeSystemConfig>().HasValue ? this.EnableSystem<IFlagChallengeSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IFlipperSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IFlipperSystemConfig>().HasValue ? this.EnableSystem<IFlipperSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IGameDifficultySystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IGameDifficultySystemConfig>().HasValue ? this.EnableSystem<IGameDifficultySystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IGradingSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IGradingSystemConfig>().HasValue ? this.EnableSystem<IGradingSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IKuroSimpleCombatKillMonsterSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IKuroSimpleCombatKillMonsterSystemConfig>().HasValue ? this.EnableSystem<IKuroSimpleCombatKillMonsterSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IKurotatoSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IKurotatoSystemConfig>().HasValue ? this.EnableSystem<IKurotatoSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.ILinkSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<ILinkSystemConfig>().HasValue ? this.EnableSystem<ILinkSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IMotorFightSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IMotorFightSystemConfig>().HasValue ? this.EnableSystem<IMotorFightSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IMotorRacingSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IMotorRacingSystemConfig>().HasValue ? this.EnableSystem<IMotorRacingSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.INightmareSettlementSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<INightmareSettlementSystemConfig>().HasValue ? this.EnableSystem<INightmareSettlementSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IRogueTowerTrialSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IRogueTowerTrialSystemConfig>().HasValue ? this.EnableSystem<IRogueTowerTrialSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.IRoleTowerSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<IRoleTowerSystemConfig>().HasValue ? this.EnableSystem<IRoleTowerSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.ISurvivorsRougeSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<ISurvivorsRougeSystemConfig>().HasValue ? this.EnableSystem<ISurvivorsRougeSystemConfig>().Value.UnPack() : null);
			break;
		case TEnableSystemConfig.ITrapDefenseSystemConfig:
			_o.EnableSystem.Value = (this.EnableSystem<ITrapDefenseSystemConfig>().HasValue ? this.EnableSystem<ITrapDefenseSystemConfig>().Value.UnPack() : null);
			break;
		}
		_o.StartWave = (StartWave.HasValue ? StartWave.Value.UnPack() : null);
		_o.DisableTrackAnim = (DisableTrackAnim.HasValue ? DisableTrackAnim.Value.UnPack() : null);
		_o.DisableSwitchGender = DisableSwitchGender;
		_o.DisableFocusMode = DisableFocusMode;
		_o.DisableSkeletalAnimationCheck = DisableSkeletalAnimationCheck;
		_o.LogicProgramSpecialProcess = (LogicProgramSpecialProcess.HasValue ? LogicProgramSpecialProcess.Value.UnPack() : null);
		_o.QuestBuffActiveRange = (QuestBuffActiveRange.HasValue ? QuestBuffActiveRange.Value.UnPack() : null);
		_o.SunSpiritProcess = (SunSpiritProcess.HasValue ? SunSpiritProcess.Value.UnPack() : null);
		_o.ModifyTrackAreaText = (ModifyTrackAreaText.HasValue ? ModifyTrackAreaText.Value.UnPack() : null);
		_o.DisableGlobalTraffic = DisableGlobalTraffic;
		_o.DisableSceneMusic = (DisableSceneMusic.HasValue ? DisableSceneMusic.Value.UnPack() : null);
		_o.DisableSystemPrompt = new List<IAreaNameSystemPromptT>();
		for (int j = 0; j < DisableSystemPromptLength; j++)
		{
			_o.DisableSystemPrompt.Add(DisableSystemPrompt(j).HasValue ? DisableSystemPrompt(j).Value.UnPack() : null);
		}
		_o.TrackCustomBoard = (TrackCustomBoard.HasValue ? TrackCustomBoard.Value.UnPack() : null);
		_o.Children = new List<TBtNodeUnion>();
		for (int k = 0; k < ChildrenLength; k++)
		{
			TBtNodeUnion tBtNodeUnion = new TBtNodeUnion();
			tBtNodeUnion.Type = ChildrenType(k);
			switch (ChildrenType(k))
			{
			case TBtNode.IActionBtNode:
				tBtNodeUnion.Value = (this.Children<IActionBtNode>(k).HasValue ? this.Children<IActionBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IActionWithResultBtNode:
				tBtNodeUnion.Value = (this.Children<IActionWithResultBtNode>(k).HasValue ? this.Children<IActionWithResultBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IAlwaysFalseBtNode:
				tBtNodeUnion.Value = (this.Children<IAlwaysFalseBtNode>(k).HasValue ? this.Children<IAlwaysFalseBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IAlwaysTrueBtNode:
				tBtNodeUnion.Value = (this.Children<IAlwaysTrueBtNode>(k).HasValue ? this.Children<IAlwaysTrueBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IChildQuestBtNode:
				tBtNodeUnion.Value = (this.Children<IChildQuestBtNode>(k).HasValue ? this.Children<IChildQuestBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IConditionBtNode:
				tBtNodeUnion.Value = (this.Children<IConditionBtNode>(k).HasValue ? this.Children<IConditionBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IConditionSelectorBtNode:
				tBtNodeUnion.Value = (this.Children<IConditionSelectorBtNode>(k).HasValue ? this.Children<IConditionSelectorBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IParallelSelectBtNode:
				tBtNodeUnion.Value = (this.Children<IParallelSelectBtNode>(k).HasValue ? this.Children<IParallelSelectBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IQuestFailedBtNode:
				tBtNodeUnion.Value = (this.Children<IQuestFailedBtNode>(k).HasValue ? this.Children<IQuestFailedBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IQuestSucceedBtNode:
				tBtNodeUnion.Value = (this.Children<IQuestSucceedBtNode>(k).HasValue ? this.Children<IQuestSucceedBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IRepeaterBtNode:
				tBtNodeUnion.Value = (this.Children<IRepeaterBtNode>(k).HasValue ? this.Children<IRepeaterBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.ISelectBtNode:
				tBtNodeUnion.Value = (this.Children<ISelectBtNode>(k).HasValue ? this.Children<ISelectBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.ISequenceBtNode:
				tBtNodeUnion.Value = (this.Children<ISequenceBtNode>(k).HasValue ? this.Children<ISequenceBtNode>(k).Value.UnPack() : null);
				break;
			case TBtNode.IStartBtNode:
				tBtNodeUnion.Value = (this.Children<IStartBtNode>(k).HasValue ? this.Children<IStartBtNode>(k).Value.UnPack() : null);
				break;
			}
			_o.Children.Add(tBtNodeUnion);
		}
		_o.Count = Count;
		_o.PerformanceSetting = (PerformanceSetting.HasValue ? PerformanceSetting.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IParallelSelectBtNode> Pack(FlatBufferBuilder builder, IParallelSelectBtNodeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		Offset<IFixProcessor> fixProcessorOffset = ((_o.FixProcessor == null) ? default(Offset<IFixProcessor>) : IFixProcessor.Pack(builder, _o.FixProcessor));
		Offset<IQuestScheduleConfig> uIConfigOffset = ((_o.UIConfig == null) ? default(Offset<IQuestScheduleConfig>) : IQuestScheduleConfig.Pack(builder, _o.UIConfig));
		Offset<IInformationViewConfig> informationViewOffset = ((_o.InformationView == null) ? default(Offset<IInformationViewConfig>) : IInformationViewConfig.Pack(builder, _o.InformationView));
		Offset<IInformationBoardConfig> informationBoardOffset = ((_o.InformationBoard == null) ? default(Offset<IInformationBoardConfig>) : IInformationBoardConfig.Pack(builder, _o.InformationBoard));
		StringOffset tidQuestAliasNameOffset = ((_o.TidQuestAliasName == null) ? default(StringOffset) : builder.CreateString(_o.TidQuestAliasName));
		StringOffset tidQuestAliasDescOffset = ((_o.TidQuestAliasDesc == null) ? default(StringOffset) : builder.CreateString(_o.TidQuestAliasDesc));
		Offset<ISaveConfig> saveConfigOffset = ((_o.SaveConfig == null) ? default(Offset<ISaveConfig>) : ISaveConfig.Pack(builder, _o.SaveConfig));
		Offset<IForceClosedRestriction> forceClosedRestrictionOffset = ((_o.ForceClosedRestriction == null) ? default(Offset<IForceClosedRestriction>) : IForceClosedRestriction.Pack(builder, _o.ForceClosedRestriction));
		VectorOffset occupationsOffset = default;
		if (_o.Occupations != null)
		{
			StringOffset[] array = new StringOffset[_o.Occupations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Occupations[i]);
			}
			occupationsOffset = CreateOccupationsVector(builder, array);
		}
		Offset<ILogicNodeOccupation> occupationConfigOffset = ((_o.OccupationConfig == null) ? default(Offset<ILogicNodeOccupation>) : ILogicNodeOccupation.Pack(builder, _o.OccupationConfig));
		Offset<IQuestStatistics> statisticsOffset = ((_o.Statistics == null) ? default(Offset<IQuestStatistics>) : IQuestStatistics.Pack(builder, _o.Statistics));
		Offset<IQuestRewardConfig> rewardConfigOffset = ((_o.RewardConfig == null) ? default(Offset<IQuestRewardConfig>) : IQuestRewardConfig.Pack(builder, _o.RewardConfig));
		TSpecialGamePlayConfig specialGamePlayConfig_type = ((_o.SpecialGamePlayConfig != null) ? _o.SpecialGamePlayConfig.Type : TSpecialGamePlayConfig.NONE);
		int specialGamePlayConfigOffset = ((_o.SpecialGamePlayConfig != null) ? TSpecialGamePlayConfigUnion.Pack(builder, _o.SpecialGamePlayConfig) : 0);
		TEnableSystemConfig enableSystem_type = ((_o.EnableSystem != null) ? _o.EnableSystem.Type : TEnableSystemConfig.NONE);
		int enableSystemOffset = ((_o.EnableSystem != null) ? TEnableSystemConfigUnion.Pack(builder, _o.EnableSystem) : 0);
		Offset<IWaveConfig> startWaveOffset = ((_o.StartWave == null) ? default(Offset<IWaveConfig>) : IWaveConfig.Pack(builder, _o.StartWave));
		Offset<IDisableTrackAnim> disableTrackAnimOffset = ((_o.DisableTrackAnim == null) ? default(Offset<IDisableTrackAnim>) : IDisableTrackAnim.Pack(builder, _o.DisableTrackAnim));
		Offset<ILogicProgramSpecialProcess> logicProgramSpecialProcessOffset = ((_o.LogicProgramSpecialProcess == null) ? default(Offset<ILogicProgramSpecialProcess>) : ILogicProgramSpecialProcess.Pack(builder, _o.LogicProgramSpecialProcess));
		Offset<IQuestBuffActiveRange> questBuffActiveRangeOffset = ((_o.QuestBuffActiveRange == null) ? default(Offset<IQuestBuffActiveRange>) : IQuestBuffActiveRange.Pack(builder, _o.QuestBuffActiveRange));
		Offset<ISunSpiritProcess> sunSpiritProcessOffset = ((_o.SunSpiritProcess == null) ? default(Offset<ISunSpiritProcess>) : ISunSpiritProcess.Pack(builder, _o.SunSpiritProcess));
		Offset<ITrackAreaText> modifyTrackAreaTextOffset = ((_o.ModifyTrackAreaText == null) ? default(Offset<ITrackAreaText>) : ITrackAreaText.Pack(builder, _o.ModifyTrackAreaText));
		Offset<IDisableSceneMusic> disableSceneMusicOffset = ((_o.DisableSceneMusic == null) ? default(Offset<IDisableSceneMusic>) : IDisableSceneMusic.Pack(builder, _o.DisableSceneMusic));
		VectorOffset disableSystemPromptOffset = default;
		if (_o.DisableSystemPrompt != null)
		{
			Offset<IAreaNameSystemPrompt>[] array2 = new Offset<IAreaNameSystemPrompt>[_o.DisableSystemPrompt.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IAreaNameSystemPrompt.Pack(builder, _o.DisableSystemPrompt[j]);
			}
			disableSystemPromptOffset = CreateDisableSystemPromptVector(builder, array2);
		}
		Offset<ITrackCustomBoardOnBtLogicNode> trackCustomBoardOffset = ((_o.TrackCustomBoard == null) ? default(Offset<ITrackCustomBoardOnBtLogicNode>) : ITrackCustomBoardOnBtLogicNode.Pack(builder, _o.TrackCustomBoard));
		VectorOffset children_typeOffset = default;
		if (_o.Children != null)
		{
			TBtNode[] array3 = new TBtNode[_o.Children.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = _o.Children[k].Type;
			}
			children_typeOffset = CreateChildrenTypeVector(builder, array3);
		}
		VectorOffset childrenOffset = default;
		if (_o.Children != null)
		{
			int[] array4 = new int[_o.Children.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = TBtNodeUnion.Pack(builder, _o.Children[l]);
			}
			childrenOffset = CreateChildrenVector(builder, array4);
		}
		Offset<IPerformanceSetting> performanceSettingOffset = ((_o.PerformanceSetting == null) ? default(Offset<IPerformanceSetting>) : IPerformanceSetting.Pack(builder, _o.PerformanceSetting));
		return CreateIParallelSelectBtNode(builder, _o.Type, _o.Id, descOffset, fixProcessorOffset, _o._FoldedForTree, _o.Disabled, uIConfigOffset, informationViewOffset, informationBoardOffset, tidQuestAliasNameOffset, tidQuestAliasDescOffset, _o.DungeonId, _o.DisableOnline, saveConfigOffset, forceClosedRestrictionOffset, occupationsOffset, occupationConfigOffset, _o.DisableSwitchOccupation, _o.BudgetCameraType, statisticsOffset, _o.CompositeTrackViewMode, rewardConfigOffset, specialGamePlayConfig_type, specialGamePlayConfigOffset, enableSystem_type, enableSystemOffset, startWaveOffset, disableTrackAnimOffset, _o.DisableSwitchGender, _o.DisableFocusMode, _o.DisableSkeletalAnimationCheck, logicProgramSpecialProcessOffset, questBuffActiveRangeOffset, sunSpiritProcessOffset, modifyTrackAreaTextOffset, _o.DisableGlobalTraffic, disableSceneMusicOffset, disableSystemPromptOffset, trackCustomBoardOffset, children_typeOffset, childrenOffset, _o.Count, performanceSettingOffset, _o.NullMask);
	}
}
