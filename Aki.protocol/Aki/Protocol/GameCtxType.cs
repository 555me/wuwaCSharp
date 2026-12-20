using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GameCtxType
{
	[OriginalName("BehaviorTree")]
	BehaviorTree = 0,
	[OriginalName("Entity")]
	Entity = 1,
	[OriginalName("NormalInteract")]
	NormalInteract = 2,
	[OriginalName("DynamicInteract")]
	DynamicInteract = 3,
	[OriginalName("RandomInteract")]
	RandomInteract = 4,
	[OriginalName("EntityStateChangeAction")]
	EntityStateChangeAction = 5,
	[OriginalName("EntityGroupAction")]
	EntityGroupAction = 6,
	[OriginalName("EntityTrigger")]
	EntityTrigger = 7,
	[OriginalName("EntityLeaveTrigger")]
	EntityLeaveTrigger = 8,
	[OriginalName("EntityDestructible")]
	EntityDestructible = 9,
	[OriginalName("EntityTimelineTrack")]
	EntityTimelineTrack = 10,
	[OriginalName("LevelPlayOpenAction")]
	LevelPlayOpenAction = 11,
	[OriginalName("LevelPlayRewardAction")]
	LevelPlayRewardAction = 12,
	[OriginalName("QuestActiveAction")]
	QuestActiveAction = 13,
	[OriginalName("QuestAcceptAction")]
	QuestAcceptAction = 14,
	[OriginalName("QuestFinishAction")]
	QuestFinishAction = 15,
	[OriginalName("ChildQuestNodeEnterAction")]
	ChildQuestNodeEnterAction = 16,
	[OriginalName("ChildQuestNodeFinishAction")]
	ChildQuestNodeFinishAction = 17,
	[OriginalName("SuccessNodeAction")]
	SuccessNodeAction = 18,
	[OriginalName("FailedNodeAction")]
	FailedNodeAction = 19,
	[OriginalName("CompositionEnterAction")]
	CompositionEnterAction = 20,
	[OriginalName("EntityConditionListeningAction")]
	EntityConditionListeningAction = 21,
	[OriginalName("PlayFlowChildQuestNode")]
	PlayFlowChildQuestNode = 22,
	[OriginalName("HandInItemChildQuestNode")]
	HandInItemChildQuestNode = 23,
	[OriginalName("DoInteractChildQuestNode")]
	DoInteractChildQuestNode = 24,
	[OriginalName("ActionGroupNodeAction")]
	ActionGroupNodeAction = 25,
	[OriginalName("ExploreSkillPullGiantAction")]
	ExploreSkillPullGiantAction = 26,
	[OriginalName("LevelPlay")]
	LevelPlay = 27,
	[OriginalName("GmLevelAction")]
	GmLevelAction = 28,
	[OriginalName("GmPlayFlow")]
	GmPlayFlow = 29,
	[OriginalName("SceneItemLifeCycleComponentCreate")]
	SceneItemLifeCycleComponentCreate = 30,
	[OriginalName("SceneItemLifeCycleComponentDetroy")]
	SceneItemLifeCycleComponentDetroy = 31,
	[OriginalName("GameCtxGm")]
	GameCtxGm = 32,
	[OriginalName("FlowActionCtx")]
	FlowActionCtx = 33,
	[OriginalName("DailyQuestTerminateAction")]
	DailyQuestTerminateAction = 34,
	[OriginalName("ChildQuestNodeFixAction")]
	ChildQuestNodeFixAction = 35,
	[OriginalName("ConditionNodeFixAction")]
	ConditionNodeFixAction = 36,
	[OriginalName("EntityFixAction")]
	EntityFixAction = 37,
	[OriginalName("ConditionNode")]
	ConditionNode = 38,
	[OriginalName("EntityBeamReceiveAction")]
	EntityBeamReceiveAction = 39,
	[OriginalName("EntityGroupFailureAction")]
	EntityGroupFailureAction = 40,
	[OriginalName("ChildQuestNodeCondition")]
	ChildQuestNodeCondition = 41,
	[OriginalName("EntityStateChangeConditionAction")]
	EntityStateChangeConditionAction = 42,
	[OriginalName("RequestPlayerGameCurrStateBt")]
	RequestPlayerGameCurrStateBt = 43,
	[OriginalName("RequestEntityCurrState")]
	RequestEntityCurrState = 44,
	[OriginalName("TriggerConditionListeningAction")]
	TriggerConditionListeningAction = 45,
	[OriginalName("FlowStartTeleport")]
	FlowStartTeleport = 46,
	[OriginalName("EntityVisibleCondition")]
	EntityVisibleCondition = 47,
	[OriginalName("FailedNodeTeleport")]
	FailedNodeTeleport = 48,
	[OriginalName("LeaveInstEscActionCtx")]
	LeaveInstEscActionCtx = 49,
	[OriginalName("TrampleActiveActionCtx")]
	TrampleActiveActionCtx = 50,
	[OriginalName("TrampleDeActiveActionCtx")]
	TrampleDeActiveActionCtx = 51,
	[OriginalName("DefaultGameCtx")]
	DefaultGameCtx = 52,
	[OriginalName("LevelPlayExploratoryCtx")]
	LevelPlayExploratoryCtx = 53,
	[OriginalName("RenjuCompleteActionCtx")]
	RenjuCompleteActionCtx = 54,
	[OriginalName("JigsawFoundationMatchedActionCtx")]
	JigsawFoundationMatchedActionCtx = 55,
	[OriginalName("CompositionFixAction")]
	CompositionFixAction = 56,
	[OriginalName("JigsawFoundationUnMatchedActionCtx")]
	JigsawFoundationUnMatchedActionCtx = 57,
	[OriginalName("HookLockPointActionCtx")]
	HookLockPointActionCtx = 58,
	[OriginalName("ClientTriggerActionCtx")]
	ClientTriggerActionCtx = 59,
	[OriginalName("ExploreSkillCustomAction")]
	ExploreSkillCustomAction = 60,
	[OriginalName("LevelSequenceFrameEventAction")]
	LevelSequenceFrameEventAction = 61,
	[OriginalName("JigsawFoundationMatchedConditionActionCtx")]
	JigsawFoundationMatchedConditionActionCtx = 62,
	[OriginalName("CameraAlertComponentCreate")]
	CameraAlertComponentCreate = 63,
	[OriginalName("RenjuExitMatchedAction")]
	RenjuExitMatchedAction = 64,
	[OriginalName("RenjuExitUnMatchedAction")]
	RenjuExitUnMatchedAction = 65,
	[OriginalName("LevelPlayDestroyAction")]
	LevelPlayDestroyAction = 66,
	[OriginalName("EffectAreaConditionListeningAction")]
	EffectAreaConditionListeningAction = 67,
	[OriginalName("OccupationInfoAction")]
	OccupationInfoAction = 68,
	[OriginalName("EntityHeadInfoCondition")]
	EntityHeadInfoCondition = 69,
	[OriginalName("TemplateSpawnerConditionListen")]
	TemplateSpawnerConditionListen = 70,
	[OriginalName("TemplateSpawnerAction")]
	TemplateSpawnerAction = 71,
	[OriginalName("BatchRefresherConditionListen")]
	BatchRefresherConditionListen = 72,
	[OriginalName("QuestDestroyAction")]
	QuestDestroyAction = 73,
	[OriginalName("RequestGameCurrState")]
	RequestGameCurrState = 74,
	[OriginalName("TemplateSpawnerStateConditionListen")]
	TemplateSpawnerStateConditionListen = 75,
	[OriginalName("CompositionConditionEnterAction")]
	CompositionConditionEnterAction = 76,
	[OriginalName("TrapDefenseSystem")]
	TrapDefenseSystem = 77,
	[OriginalName("SceneItemSequenceFrameEventActionCtx")]
	SceneItemSequenceFrameEventActionCtx = 78,
	[OriginalName("TargetGearHitPart")]
	TargetGearHitPart = 79,
	[OriginalName("GlobalFixCtx")]
	GlobalFixCtx = 80,
	[OriginalName("ChildQuestNodeStuckCheckAction")]
	ChildQuestNodeStuckCheckAction = 81,
	[OriginalName("GameCurrFetchVar")]
	GameCurrFetchVar = 82,
	[OriginalName("EntityAfterConditionActionCtx")]
	EntityAfterConditionActionCtx = 83,
	[OriginalName("ChildQuestNodePreCondition")]
	ChildQuestNodePreCondition = 84,
	[OriginalName("BtNodePreCondition")]
	BtNodePreCondition = 85,
	[OriginalName("DynamicSpawnMonsterRefresherConditionListen")]
	DynamicSpawnMonsterRefresherConditionListen = 86,
	[OriginalName("BeamCastHitPlayerActionCtx")]
	BeamCastHitPlayerActionCtx = 87,
	[OriginalName("MotorSliderCtx")]
	MotorSliderCtx = 88,
	[OriginalName("RollBlockGamePlayActionCtx")]
	RollBlockGamePlayActionCtx = 89,
	[OriginalName("MotorParkourSystem")]
	MotorParkourSystem = 90,
	[OriginalName("TransferCtx")]
	TransferCtx = 91,
	[OriginalName("SystemModuleDataSyncComponent")]
	SystemModuleDataSyncComponent = 92,
	[OriginalName("DynamicEntityRewardCtx")]
	DynamicEntityRewardCtx = 93,
	[OriginalName("ExploreSkillAction")]
	ExploreSkillAction = 94,
	[OriginalName("MotorFightActivity")]
	MotorFightActivity = 95,
	[OriginalName("PasserByNpcSpawnerConditionListenCtx")]
	PasserByNpcSpawnerConditionListenCtx = 96,
	[OriginalName("EffectAreaListeningAction")]
	EffectAreaListeningAction = 97,
	[OriginalName("SurvivorsSystem")]
	SurvivorsSystem = 98,
	[OriginalName("TimeScheduleConditionCtx")]
	TimeScheduleConditionCtx = 99,
	[OriginalName("EntityBeamReceiveConditionCtx")]
	EntityBeamReceiveConditionCtx = 100,
	[OriginalName("FlowerPollutionActionCtx")]
	FlowerPollutionActionCtx = 101,
	[OriginalName("KurotatoSystem")]
	KurotatoSystem = 102,
	[OriginalName("EntityQuickHackSkill")]
	EntityQuickHackSkill = 103,
	[OriginalName("RecallQuestActiveAction")]
	RecallQuestActiveAction = 104,
	[OriginalName("RecallQuestAcceptAction")]
	RecallQuestAcceptAction = 105,
	[OriginalName("RecallQuestFinishAction")]
	RecallQuestFinishAction = 106,
	[OriginalName("RecallQuestDestroyAction")]
	RecallQuestDestroyAction = 107,
	[OriginalName("EdDebugEnterAction")]
	EdDebugEnterAction = 3401,
	[OriginalName("SetClientGlobalVarAction")]
	SetClientGlobalVarAction = 3402,
	[OriginalName("CasketTrigger")]
	CasketTrigger = 3501,
	[OriginalName("FoundationCoreOperate")]
	FoundationCoreOperate = 3502,
	[OriginalName("TargetGearActionByHitType")]
	TargetGearActionByHitType = 3701,
	[OriginalName("LoopTeleportVolume")]
	LoopTeleportVolume = 3702,
	[OriginalName("LongPressInteract")]
	LongPressInteract = 3703,
	[OriginalName("LevelPlayActiveConditionCtx")]
	LevelPlayActiveConditionCtx = 3801,
	[OriginalName("FollowShooterInteractPointAction")]
	FollowShooterInteractPointAction = 4001,
	[OriginalName("ExploreSkillActionGroup")]
	ExploreSkillActionGroup = 4002
}
