using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public EQuest Type { get; set; }

	public EQuestSubType SubType { get; set; }

	public int Id { get; set; }

	public int DungeonId { get; set; }

	public List<ESystemModuleName> BindSystems { get; set; }

	public string TidName { get; set; }

	public string Key { get; set; }

	public string TidDesc { get; set; }

	public EQuestOnlineType OnlineType { get; set; }

	public bool IsAutoTrack { get; set; }

	public bool IsAutoCoverCurTrack { get; set; }

	public int RewardId { get; set; }

	public EQuestRegion RegionId { get; set; }

	public int ChapterId { get; set; }

	public int TagId { get; set; }

	public int FunctionId { get; set; }

	public string RoleId { get; set; }

	public EDistrubuteType DistributeType { get; set; }

	public IDistributeParamsT DistributeParams { get; set; }

	public bool IsHideAcceptMarkOnNpc { get; set; }

	public bool IsHideInTaskList { get; set; }

	public IAccessQuestConditionT ProvideType { get; set; }

	public IAccessQuestConditionT AutoTrackConditions { get; set; }

	public List<int> RecommendPreQuest { get; set; }

	public int RecommendationPriority { get; set; }

	public IQuestUnlockDelayTimeT UnlockDelayTime { get; set; }

	public IPreShowInfoT PreShowInfo { get; set; }

	public IAddInteractOptionT AddInteractOption { get; set; }

	public List<IActionInfoT> ActiveActions { get; set; }

	public List<IActionInfoT> AcceptActions { get; set; }

	public List<IActionInfoT> FinishActions { get; set; }

	public List<IActionInfoT> TerminateActions { get; set; }

	public List<IActionInfoT> TerminateActions2 { get; set; }

	public List<int> ReferenceAllEntity { get; set; }

	public int ActivityId { get; set; }

	public IFocusModeSettingT FocusModeSetting { get; set; }

	public IHardBattleModeSettingT HardBattleModeSetting { get; set; }

	public bool DelayDestroy { get; set; }

	public IBehaviorTreeT Tree { get; set; }

	public IQuestRecallConfigT RecallConfig { get; set; }

	public IEntityRefSearchPropT _EntityRefSearch { get; set; }

	public List<string> _HighlightDataPaths { get; set; }

	public string _FocusDataPath { get; set; }

	public uint NullMask { get; set; }

	public IQuestT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Type = EQuest.None;
		SubType = EQuestSubType.None;
		Id = 0;
		DungeonId = 0;
		BindSystems = null;
		TidName = null;
		Key = null;
		TidDesc = null;
		OnlineType = EQuestOnlineType.SingleHangUpOnline;
		IsAutoTrack = false;
		IsAutoCoverCurTrack = false;
		RewardId = 0;
		RegionId = EQuestRegion.None;
		ChapterId = 0;
		TagId = 0;
		FunctionId = 0;
		RoleId = null;
		DistributeType = EDistrubuteType.Interact;
		DistributeParams = null;
		IsHideAcceptMarkOnNpc = false;
		IsHideInTaskList = false;
		ProvideType = null;
		AutoTrackConditions = null;
		RecommendPreQuest = null;
		RecommendationPriority = 0;
		UnlockDelayTime = null;
		PreShowInfo = null;
		AddInteractOption = null;
		ActiveActions = null;
		AcceptActions = null;
		FinishActions = null;
		TerminateActions = null;
		TerminateActions2 = null;
		ReferenceAllEntity = null;
		ActivityId = 0;
		FocusModeSetting = null;
		HardBattleModeSetting = null;
		DelayDestroy = false;
		Tree = null;
		RecallConfig = null;
		_EntityRefSearch = null;
		_HighlightDataPaths = null;
		_FocusDataPath = null;
		NullMask = 0u;
	}
}
