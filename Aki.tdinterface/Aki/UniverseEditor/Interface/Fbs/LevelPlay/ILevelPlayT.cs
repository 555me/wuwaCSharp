using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public int Id { get; set; }

	public string Key { get; set; }

	public ELevelPlayType Type { get; set; }

	public EDecisionBtType DecisionBtType { get; set; }

	public int PrefabId { get; set; }

	public List<ESystemModuleName> BindSystems { get; set; }

	public string TidName { get; set; }

	public int LevelId { get; set; }

	public int PackId { get; set; }

	public int InstanceId { get; set; }

	public bool IsOnlineStandalone { get; set; }

	public List<string> SpecifiedOnlineStandaloneParentUids { get; set; }

	public ELevelPlayOnlineType OnlineType { get; set; }

	public string InternalDest { get; set; }

	public int LevelAdditiveId { get; set; }

	public int LevelAiTeamLevelId { get; set; }

	public ILevelPlayZaxisT LevelPlayZaxis { get; set; }

	public int LevelPlayEntityId { get; set; }

	public int EnterRadius { get; set; }

	public int LeaveRadius { get; set; }

	public bool DelayRefresh { get; set; }

	public bool DelayDestroy { get; set; }

	public bool NotAllowHidedByGroup { get; set; }

	public bool AutoRestoreTreeAddedPlayerBuff { get; set; }

	public List<IActionInfoT> EnterInRangeActions { get; set; }

	public List<IActionInfoT> LevelPlayCloseActions { get; set; }

	public ILevelPlayMarkT LevelPlayMark { get; set; }

	public ILevelPlayTrackT LevelPlayTrack { get; set; }

	public TLevelPlayRewardUnion LevelPlayRewardConfig { get; set; }

	public TLevelPlayRefreshUnion LevelPlayRefreshConfig { get; set; }

	public ILevelPlayOpenConditionT LevelPlayOpenCondition { get; set; }

	public ILevelPlayActiveT LevelPlayActive { get; set; }

	public List<IActionInfoT> LevelPlayOpenActions { get; set; }

	public List<IActionInfoT> EscActionsAfterDungeonCompletion { get; set; }

	public int ExploratoryDegree { get; set; }

	public ILevelPlayExploratoryConfigT ExploratoryConfig { get; set; }

	public List<int> ReferenceAllEntity { get; set; }

	public IBehaviorTreeT Tree { get; set; }

	public ILevelPlayFixProcessorT FixProcessor { get; set; }

	public int CustomIcon { get; set; }

	public int CustomTrackUiIcon { get; set; }

	public IRangeAbsorbPhantomT RangeAbsorbPhantom { get; set; }

	public IRewardConfigT RewardConfig { get; set; }

	public bool IsTrackOnlyWhenQuestBind { get; set; }

	public ILevelPlayRecallConfigT RecallConfig { get; set; }

	public IEntityRefSearchPropT _EntityRefSearch { get; set; }

	public List<string> _HighlightDataPaths { get; set; }

	public string _FocusDataPath { get; set; }

	public uint NullMask { get; set; }

	public ILevelPlayT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Id = 0;
		Key = null;
		Type = ELevelPlayType.SilentArea;
		DecisionBtType = EDecisionBtType.Bvb;
		PrefabId = 0;
		BindSystems = null;
		TidName = null;
		LevelId = 0;
		PackId = 0;
		InstanceId = 0;
		IsOnlineStandalone = false;
		SpecifiedOnlineStandaloneParentUids = null;
		OnlineType = ELevelPlayOnlineType.Local;
		InternalDest = null;
		LevelAdditiveId = 0;
		LevelAiTeamLevelId = 0;
		LevelPlayZaxis = null;
		LevelPlayEntityId = 0;
		EnterRadius = 0;
		LeaveRadius = 0;
		DelayRefresh = false;
		DelayDestroy = false;
		NotAllowHidedByGroup = false;
		AutoRestoreTreeAddedPlayerBuff = false;
		EnterInRangeActions = null;
		LevelPlayCloseActions = null;
		LevelPlayMark = null;
		LevelPlayTrack = null;
		LevelPlayRewardConfig = null;
		LevelPlayRefreshConfig = null;
		LevelPlayOpenCondition = null;
		LevelPlayActive = null;
		LevelPlayOpenActions = null;
		EscActionsAfterDungeonCompletion = null;
		ExploratoryDegree = 0;
		ExploratoryConfig = null;
		ReferenceAllEntity = null;
		Tree = null;
		FixProcessor = null;
		CustomIcon = 0;
		CustomTrackUiIcon = 0;
		RangeAbsorbPhantom = null;
		RewardConfig = null;
		IsTrackOnlyWhenQuestBind = false;
		RecallConfig = null;
		_EntityRefSearch = null;
		_HighlightDataPaths = null;
		_FocusDataPath = null;
		NullMask = 0u;
	}
}
