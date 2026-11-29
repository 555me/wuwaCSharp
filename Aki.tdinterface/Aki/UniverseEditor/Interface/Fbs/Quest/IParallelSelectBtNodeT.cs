using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IParallelSelectBtNodeT
{
	public EBtNode Type { get; set; }

	public int Id { get; set; }

	public string Desc { get; set; }

	public IFixProcessorT FixProcessor { get; set; }

	public bool _FoldedForTree { get; set; }

	public bool Disabled { get; set; }

	public IQuestScheduleConfigT UIConfig { get; set; }

	public IInformationViewConfigT InformationView { get; set; }

	public IInformationBoardConfigT InformationBoard { get; set; }

	public string TidQuestAliasName { get; set; }

	public string TidQuestAliasDesc { get; set; }

	public int DungeonId { get; set; }

	public bool DisableOnline { get; set; }

	public ISaveConfigT SaveConfig { get; set; }

	public IForceClosedRestrictionT ForceClosedRestriction { get; set; }

	public List<string> Occupations { get; set; }

	public ILogicNodeOccupationT OccupationConfig { get; set; }

	public bool DisableSwitchOccupation { get; set; }

	public EBudgetCameraType BudgetCameraType { get; set; }

	public IQuestStatisticsT Statistics { get; set; }

	public ETrackViewMode CompositeTrackViewMode { get; set; }

	public IQuestRewardConfigT RewardConfig { get; set; }

	public TSpecialGamePlayConfigUnion SpecialGamePlayConfig { get; set; }

	public TEnableSystemConfigUnion EnableSystem { get; set; }

	public IWaveConfigT StartWave { get; set; }

	public IDisableTrackAnimT DisableTrackAnim { get; set; }

	public bool DisableSwitchGender { get; set; }

	public bool DisableFocusMode { get; set; }

	public bool DisableSkeletalAnimationCheck { get; set; }

	public ILogicProgramSpecialProcessT LogicProgramSpecialProcess { get; set; }

	public IQuestBuffActiveRangeT QuestBuffActiveRange { get; set; }

	public ISunSpiritProcessT SunSpiritProcess { get; set; }

	public ITrackAreaTextT ModifyTrackAreaText { get; set; }

	public bool DisableGlobalTraffic { get; set; }

	public IDisableSceneMusicT DisableSceneMusic { get; set; }

	public List<IAreaNameSystemPromptT> DisableSystemPrompt { get; set; }

	public ITrackCustomBoardOnBtLogicNodeT TrackCustomBoard { get; set; }

	public List<TBtNodeUnion> Children { get; set; }

	public EConditionCount Count { get; set; }

	public IPerformanceSettingT PerformanceSetting { get; set; }

	public ushort NullMask { get; set; }

	public IParallelSelectBtNodeT()
	{
		Type = EBtNode.Start;
		Id = 0;
		Desc = null;
		FixProcessor = null;
		_FoldedForTree = false;
		Disabled = false;
		UIConfig = null;
		InformationView = null;
		InformationBoard = null;
		TidQuestAliasName = null;
		TidQuestAliasDesc = null;
		DungeonId = 0;
		DisableOnline = false;
		SaveConfig = null;
		ForceClosedRestriction = null;
		Occupations = null;
		OccupationConfig = null;
		DisableSwitchOccupation = false;
		BudgetCameraType = EBudgetCameraType.Role;
		Statistics = null;
		CompositeTrackViewMode = ETrackViewMode.All;
		RewardConfig = null;
		SpecialGamePlayConfig = null;
		EnableSystem = null;
		StartWave = null;
		DisableTrackAnim = null;
		DisableSwitchGender = false;
		DisableFocusMode = false;
		DisableSkeletalAnimationCheck = false;
		LogicProgramSpecialProcess = null;
		QuestBuffActiveRange = null;
		SunSpiritProcess = null;
		ModifyTrackAreaText = null;
		DisableGlobalTraffic = false;
		DisableSceneMusic = null;
		DisableSystemPrompt = null;
		TrackCustomBoard = null;
		Children = null;
		Count = EConditionCount.All;
		PerformanceSetting = null;
		NullMask = 0;
	}
}
