using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public static class IGmCommand_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IGmCommand_Union)typeId switch
		{
			IGmCommand_Union.IGmCommand => IGmCommandVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISkipToLevelPlayNode => ISkipToLevelPlayNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IFinishCurrentLevelPlayNode => IFinishCurrentLevelPlayNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToCurLevelPlayTrackPosition => ITeleportToCurLevelPlayTrackPositionVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGmSetLevelPlaySwitchForce => IGmSetLevelPlaySwitchForceVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGmSetLevelPlayUpdateForce => IGmSetLevelPlayUpdateForceVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToLevelPlayCenter => ITeleportToLevelPlayCenterVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISkipToQuestNode => ISkipToQuestNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IFinishCurrentTrackQuestNode => IFinishCurrentTrackQuestNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToCurQuestTrackPosition => ITeleportToCurQuestTrackPositionVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IAcceptQuest => IAcceptQuestVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IUnlockQuest => IUnlockQuestVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IPlayFlowForGm => IPlayFlowForGmVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISkipToInstanceDungeonNode => ISkipToInstanceDungeonNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IFinishCurTrackDungeonNode => IFinishCurTrackDungeonNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToCurDungeonTrackPosition => ITeleportToCurDungeonTrackPositionVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IResetCurrentDungeon => IResetCurrentDungeonVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IExitDungeonInGm => IExitDungeonInGmVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGmRoguelikeStartInGm => IGmRoguelikeStartInGmVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGmGotoRogueRoomInGm => IGmGotoRogueRoomInGmVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IUnlockEntityForGm => IUnlockEntityForGmVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToEntity => ITeleportToEntityVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGmTeleportToEntity => IGmTeleportToEntityVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IOpenDungeonEntrance => IOpenDungeonEntranceVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IShowTipsView => IShowTipsViewVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IShieldGuide => IShieldGuideVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IOpenFunc => IOpenFuncVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISetTime => ISetTimeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IUnlockAllExploreSkill => IUnlockAllExploreSkillVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IActivateTeleport => IActivateTeleportVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISetUnopenedAreaPullback => ISetUnopenedAreaPullbackVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToPos => ITeleportToPosVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ITeleportToPosInWorld => ITeleportToPosInWorldVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IUnfreezeInstanceLimit => IUnfreezeInstanceLimitVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IUpdateSceneRoles => IUpdateSceneRolesVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IAddAllRole => IAddAllRoleVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IAddNewRole => IAddNewRoleVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISetAllRoleToGraduate => ISetAllRoleToGraduateVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IAddAllItem => IAddAllItemVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IAddItem => IAddItemVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IAddAllPhantom => IAddAllPhantomVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGetAllGraduatedPhantom => IGetAllGraduatedPhantomVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGetAllGraduatedWeapon => IGetAllGraduatedWeaponVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISetEquippedWeaponToGraduate => ISetEquippedWeaponToGraduateVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IEquipGraduatedWeaponToTeam => IEquipGraduatedWeaponToTeamVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IExecuteActionList => IExecuteActionListVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IOpenBackLoginView => IOpenBackLoginViewVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISavePlayerData => ISavePlayerDataVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IBrokenRockHotFix => IBrokenRockHotFixVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ISetVar => ISetVarVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IGoToNode => IGoToNodeVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.ICustomTextGm => ICustomTextGmVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IStartCombatOperationCapture => IStartCombatOperationCaptureVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IStopCombatOperationCapture => IStopCombatOperationCaptureVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IRecordCombatOperationCaptureCheckpoint => IRecordCombatOperationCaptureCheckpointVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IStartCombatOperationReplay => IStartCombatOperationReplayVerify.Verify(verifier, tablePos), 
			IGmCommand_Union.IStopCombatOperationReplay => IStopCombatOperationReplayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
