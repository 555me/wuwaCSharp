using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public static class TGmCommandVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGmCommand)typeId switch
		{
			TGmCommand.IAcceptQuest => IAcceptQuestVerify.Verify(verifier, tablePos), 
			TGmCommand.IActivateTeleport => IActivateTeleportVerify.Verify(verifier, tablePos), 
			TGmCommand.IAddAllItem => IAddAllItemVerify.Verify(verifier, tablePos), 
			TGmCommand.IAddAllPhantom => IAddAllPhantomVerify.Verify(verifier, tablePos), 
			TGmCommand.IAddAllRole => IAddAllRoleVerify.Verify(verifier, tablePos), 
			TGmCommand.IAddItem => IAddItemVerify.Verify(verifier, tablePos), 
			TGmCommand.IAddNewRole => IAddNewRoleVerify.Verify(verifier, tablePos), 
			TGmCommand.IBrokenRockHotFix => IBrokenRockHotFixVerify.Verify(verifier, tablePos), 
			TGmCommand.ICustomTextGm => ICustomTextGmVerify.Verify(verifier, tablePos), 
			TGmCommand.IEquipGraduatedWeaponToTeam => IEquipGraduatedWeaponToTeamVerify.Verify(verifier, tablePos), 
			TGmCommand.IExecuteActionList => IExecuteActionListVerify.Verify(verifier, tablePos), 
			TGmCommand.IExitDungeonInGm => IExitDungeonInGmVerify.Verify(verifier, tablePos), 
			TGmCommand.IFinishCurrentLevelPlayNode => IFinishCurrentLevelPlayNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.IFinishCurrentTrackQuestNode => IFinishCurrentTrackQuestNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.IFinishCurTrackDungeonNode => IFinishCurTrackDungeonNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.IGetAllGraduatedPhantom => IGetAllGraduatedPhantomVerify.Verify(verifier, tablePos), 
			TGmCommand.IGetAllGraduatedWeapon => IGetAllGraduatedWeaponVerify.Verify(verifier, tablePos), 
			TGmCommand.IGmGotoRogueRoomInGm => IGmGotoRogueRoomInGmVerify.Verify(verifier, tablePos), 
			TGmCommand.IGmRoguelikeStartInGm => IGmRoguelikeStartInGmVerify.Verify(verifier, tablePos), 
			TGmCommand.IGmSetLevelPlaySwitchForce => IGmSetLevelPlaySwitchForceVerify.Verify(verifier, tablePos), 
			TGmCommand.IGmSetLevelPlayUpdateForce => IGmSetLevelPlayUpdateForceVerify.Verify(verifier, tablePos), 
			TGmCommand.IGmTeleportToEntity => IGmTeleportToEntityVerify.Verify(verifier, tablePos), 
			TGmCommand.IGoToNode => IGoToNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.IOpenBackLoginView => IOpenBackLoginViewVerify.Verify(verifier, tablePos), 
			TGmCommand.IOpenDungeonEntrance => IOpenDungeonEntranceVerify.Verify(verifier, tablePos), 
			TGmCommand.IOpenFunc => IOpenFuncVerify.Verify(verifier, tablePos), 
			TGmCommand.IPlayFlowForGm => IPlayFlowForGmVerify.Verify(verifier, tablePos), 
			TGmCommand.IRecordCombatOperationCaptureCheckpoint => IRecordCombatOperationCaptureCheckpointVerify.Verify(verifier, tablePos), 
			TGmCommand.IResetCurrentDungeon => IResetCurrentDungeonVerify.Verify(verifier, tablePos), 
			TGmCommand.ISavePlayerData => ISavePlayerDataVerify.Verify(verifier, tablePos), 
			TGmCommand.ISetAllRoleToGraduate => ISetAllRoleToGraduateVerify.Verify(verifier, tablePos), 
			TGmCommand.ISetEquippedWeaponToGraduate => ISetEquippedWeaponToGraduateVerify.Verify(verifier, tablePos), 
			TGmCommand.ISetTime => ISetTimeVerify.Verify(verifier, tablePos), 
			TGmCommand.ISetUnopenedAreaPullback => ISetUnopenedAreaPullbackVerify.Verify(verifier, tablePos), 
			TGmCommand.ISetVar => ISetVarVerify.Verify(verifier, tablePos), 
			TGmCommand.IShieldGuide => IShieldGuideVerify.Verify(verifier, tablePos), 
			TGmCommand.IShowTipsView => IShowTipsViewVerify.Verify(verifier, tablePos), 
			TGmCommand.ISkipToInstanceDungeonNode => ISkipToInstanceDungeonNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.ISkipToLevelPlayNode => ISkipToLevelPlayNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.ISkipToQuestNode => ISkipToQuestNodeVerify.Verify(verifier, tablePos), 
			TGmCommand.IStartCombatOperationCapture => IStartCombatOperationCaptureVerify.Verify(verifier, tablePos), 
			TGmCommand.IStartCombatOperationReplay => IStartCombatOperationReplayVerify.Verify(verifier, tablePos), 
			TGmCommand.IStopCombatOperationCapture => IStopCombatOperationCaptureVerify.Verify(verifier, tablePos), 
			TGmCommand.IStopCombatOperationReplay => IStopCombatOperationReplayVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToCurDungeonTrackPosition => ITeleportToCurDungeonTrackPositionVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToCurLevelPlayTrackPosition => ITeleportToCurLevelPlayTrackPositionVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToCurQuestTrackPosition => ITeleportToCurQuestTrackPositionVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToEntity => ITeleportToEntityVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToLevelPlayCenter => ITeleportToLevelPlayCenterVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToPos => ITeleportToPosVerify.Verify(verifier, tablePos), 
			TGmCommand.ITeleportToPosInWorld => ITeleportToPosInWorldVerify.Verify(verifier, tablePos), 
			TGmCommand.IUnfreezeInstanceLimit => IUnfreezeInstanceLimitVerify.Verify(verifier, tablePos), 
			TGmCommand.IUnlockAllExploreSkill => IUnlockAllExploreSkillVerify.Verify(verifier, tablePos), 
			TGmCommand.IUnlockEntityForGm => IUnlockEntityForGmVerify.Verify(verifier, tablePos), 
			TGmCommand.IUnlockQuest => IUnlockQuestVerify.Verify(verifier, tablePos), 
			TGmCommand.IUpdateSceneRoles => IUpdateSceneRolesVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
