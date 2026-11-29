using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IGmCommand_UnionUnion
{
	public IGmCommand_Union Type { get; set; }

	public object Value { get; set; }

	public IGmCommand_UnionUnion()
	{
		Type = IGmCommand_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGmCommandT AsIGmCommand()
	{
		return As<IGmCommandT>();
	}

	public static IGmCommand_UnionUnion FromIGmCommand(IGmCommandT _igmcommand)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGmCommand,
			Value = _igmcommand
		};
	}

	public ISkipToLevelPlayNodeT AsISkipToLevelPlayNode()
	{
		return As<ISkipToLevelPlayNodeT>();
	}

	public static IGmCommand_UnionUnion FromISkipToLevelPlayNode(ISkipToLevelPlayNodeT _iskiptolevelplaynode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISkipToLevelPlayNode,
			Value = _iskiptolevelplaynode
		};
	}

	public IFinishCurrentLevelPlayNodeT AsIFinishCurrentLevelPlayNode()
	{
		return As<IFinishCurrentLevelPlayNodeT>();
	}

	public static IGmCommand_UnionUnion FromIFinishCurrentLevelPlayNode(IFinishCurrentLevelPlayNodeT _ifinishcurrentlevelplaynode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IFinishCurrentLevelPlayNode,
			Value = _ifinishcurrentlevelplaynode
		};
	}

	public ITeleportToCurLevelPlayTrackPositionT AsITeleportToCurLevelPlayTrackPosition()
	{
		return As<ITeleportToCurLevelPlayTrackPositionT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToCurLevelPlayTrackPosition(ITeleportToCurLevelPlayTrackPositionT _iteleporttocurlevelplaytrackposition)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToCurLevelPlayTrackPosition,
			Value = _iteleporttocurlevelplaytrackposition
		};
	}

	public IGmSetLevelPlaySwitchForceT AsIGmSetLevelPlaySwitchForce()
	{
		return As<IGmSetLevelPlaySwitchForceT>();
	}

	public static IGmCommand_UnionUnion FromIGmSetLevelPlaySwitchForce(IGmSetLevelPlaySwitchForceT _igmsetlevelplayswitchforce)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGmSetLevelPlaySwitchForce,
			Value = _igmsetlevelplayswitchforce
		};
	}

	public IGmSetLevelPlayUpdateForceT AsIGmSetLevelPlayUpdateForce()
	{
		return As<IGmSetLevelPlayUpdateForceT>();
	}

	public static IGmCommand_UnionUnion FromIGmSetLevelPlayUpdateForce(IGmSetLevelPlayUpdateForceT _igmsetlevelplayupdateforce)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGmSetLevelPlayUpdateForce,
			Value = _igmsetlevelplayupdateforce
		};
	}

	public ITeleportToLevelPlayCenterT AsITeleportToLevelPlayCenter()
	{
		return As<ITeleportToLevelPlayCenterT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToLevelPlayCenter(ITeleportToLevelPlayCenterT _iteleporttolevelplaycenter)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToLevelPlayCenter,
			Value = _iteleporttolevelplaycenter
		};
	}

	public ISkipToQuestNodeT AsISkipToQuestNode()
	{
		return As<ISkipToQuestNodeT>();
	}

	public static IGmCommand_UnionUnion FromISkipToQuestNode(ISkipToQuestNodeT _iskiptoquestnode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISkipToQuestNode,
			Value = _iskiptoquestnode
		};
	}

	public IFinishCurrentTrackQuestNodeT AsIFinishCurrentTrackQuestNode()
	{
		return As<IFinishCurrentTrackQuestNodeT>();
	}

	public static IGmCommand_UnionUnion FromIFinishCurrentTrackQuestNode(IFinishCurrentTrackQuestNodeT _ifinishcurrenttrackquestnode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IFinishCurrentTrackQuestNode,
			Value = _ifinishcurrenttrackquestnode
		};
	}

	public ITeleportToCurQuestTrackPositionT AsITeleportToCurQuestTrackPosition()
	{
		return As<ITeleportToCurQuestTrackPositionT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToCurQuestTrackPosition(ITeleportToCurQuestTrackPositionT _iteleporttocurquesttrackposition)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToCurQuestTrackPosition,
			Value = _iteleporttocurquesttrackposition
		};
	}

	public IAcceptQuestT AsIAcceptQuest()
	{
		return As<IAcceptQuestT>();
	}

	public static IGmCommand_UnionUnion FromIAcceptQuest(IAcceptQuestT _iacceptquest)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IAcceptQuest,
			Value = _iacceptquest
		};
	}

	public IUnlockQuestT AsIUnlockQuest()
	{
		return As<IUnlockQuestT>();
	}

	public static IGmCommand_UnionUnion FromIUnlockQuest(IUnlockQuestT _iunlockquest)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IUnlockQuest,
			Value = _iunlockquest
		};
	}

	public IPlayFlowForGmT AsIPlayFlowForGm()
	{
		return As<IPlayFlowForGmT>();
	}

	public static IGmCommand_UnionUnion FromIPlayFlowForGm(IPlayFlowForGmT _iplayflowforgm)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IPlayFlowForGm,
			Value = _iplayflowforgm
		};
	}

	public ISkipToInstanceDungeonNodeT AsISkipToInstanceDungeonNode()
	{
		return As<ISkipToInstanceDungeonNodeT>();
	}

	public static IGmCommand_UnionUnion FromISkipToInstanceDungeonNode(ISkipToInstanceDungeonNodeT _iskiptoinstancedungeonnode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISkipToInstanceDungeonNode,
			Value = _iskiptoinstancedungeonnode
		};
	}

	public IFinishCurTrackDungeonNodeT AsIFinishCurTrackDungeonNode()
	{
		return As<IFinishCurTrackDungeonNodeT>();
	}

	public static IGmCommand_UnionUnion FromIFinishCurTrackDungeonNode(IFinishCurTrackDungeonNodeT _ifinishcurtrackdungeonnode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IFinishCurTrackDungeonNode,
			Value = _ifinishcurtrackdungeonnode
		};
	}

	public ITeleportToCurDungeonTrackPositionT AsITeleportToCurDungeonTrackPosition()
	{
		return As<ITeleportToCurDungeonTrackPositionT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToCurDungeonTrackPosition(ITeleportToCurDungeonTrackPositionT _iteleporttocurdungeontrackposition)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToCurDungeonTrackPosition,
			Value = _iteleporttocurdungeontrackposition
		};
	}

	public IResetCurrentDungeonT AsIResetCurrentDungeon()
	{
		return As<IResetCurrentDungeonT>();
	}

	public static IGmCommand_UnionUnion FromIResetCurrentDungeon(IResetCurrentDungeonT _iresetcurrentdungeon)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IResetCurrentDungeon,
			Value = _iresetcurrentdungeon
		};
	}

	public IExitDungeonInGmT AsIExitDungeonInGm()
	{
		return As<IExitDungeonInGmT>();
	}

	public static IGmCommand_UnionUnion FromIExitDungeonInGm(IExitDungeonInGmT _iexitdungeoningm)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IExitDungeonInGm,
			Value = _iexitdungeoningm
		};
	}

	public IGmRoguelikeStartInGmT AsIGmRoguelikeStartInGm()
	{
		return As<IGmRoguelikeStartInGmT>();
	}

	public static IGmCommand_UnionUnion FromIGmRoguelikeStartInGm(IGmRoguelikeStartInGmT _igmroguelikestartingm)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGmRoguelikeStartInGm,
			Value = _igmroguelikestartingm
		};
	}

	public IGmGotoRogueRoomInGmT AsIGmGotoRogueRoomInGm()
	{
		return As<IGmGotoRogueRoomInGmT>();
	}

	public static IGmCommand_UnionUnion FromIGmGotoRogueRoomInGm(IGmGotoRogueRoomInGmT _igmgotorogueroomingm)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGmGotoRogueRoomInGm,
			Value = _igmgotorogueroomingm
		};
	}

	public IUnlockEntityForGmT AsIUnlockEntityForGm()
	{
		return As<IUnlockEntityForGmT>();
	}

	public static IGmCommand_UnionUnion FromIUnlockEntityForGm(IUnlockEntityForGmT _iunlockentityforgm)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IUnlockEntityForGm,
			Value = _iunlockentityforgm
		};
	}

	public ITeleportToEntityT AsITeleportToEntity()
	{
		return As<ITeleportToEntityT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToEntity(ITeleportToEntityT _iteleporttoentity)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToEntity,
			Value = _iteleporttoentity
		};
	}

	public IGmTeleportToEntityT AsIGmTeleportToEntity()
	{
		return As<IGmTeleportToEntityT>();
	}

	public static IGmCommand_UnionUnion FromIGmTeleportToEntity(IGmTeleportToEntityT _igmteleporttoentity)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGmTeleportToEntity,
			Value = _igmteleporttoentity
		};
	}

	public IOpenDungeonEntranceT AsIOpenDungeonEntrance()
	{
		return As<IOpenDungeonEntranceT>();
	}

	public static IGmCommand_UnionUnion FromIOpenDungeonEntrance(IOpenDungeonEntranceT _iopendungeonentrance)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IOpenDungeonEntrance,
			Value = _iopendungeonentrance
		};
	}

	public IShowTipsViewT AsIShowTipsView()
	{
		return As<IShowTipsViewT>();
	}

	public static IGmCommand_UnionUnion FromIShowTipsView(IShowTipsViewT _ishowtipsview)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IShowTipsView,
			Value = _ishowtipsview
		};
	}

	public IShieldGuideT AsIShieldGuide()
	{
		return As<IShieldGuideT>();
	}

	public static IGmCommand_UnionUnion FromIShieldGuide(IShieldGuideT _ishieldguide)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IShieldGuide,
			Value = _ishieldguide
		};
	}

	public IOpenFuncT AsIOpenFunc()
	{
		return As<IOpenFuncT>();
	}

	public static IGmCommand_UnionUnion FromIOpenFunc(IOpenFuncT _iopenfunc)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IOpenFunc,
			Value = _iopenfunc
		};
	}

	public ISetTimeT AsISetTime()
	{
		return As<ISetTimeT>();
	}

	public static IGmCommand_UnionUnion FromISetTime(ISetTimeT _isettime)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISetTime,
			Value = _isettime
		};
	}

	public IUnlockAllExploreSkillT AsIUnlockAllExploreSkill()
	{
		return As<IUnlockAllExploreSkillT>();
	}

	public static IGmCommand_UnionUnion FromIUnlockAllExploreSkill(IUnlockAllExploreSkillT _iunlockallexploreskill)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IUnlockAllExploreSkill,
			Value = _iunlockallexploreskill
		};
	}

	public IActivateTeleportT AsIActivateTeleport()
	{
		return As<IActivateTeleportT>();
	}

	public static IGmCommand_UnionUnion FromIActivateTeleport(IActivateTeleportT _iactivateteleport)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IActivateTeleport,
			Value = _iactivateteleport
		};
	}

	public ISetUnopenedAreaPullbackT AsISetUnopenedAreaPullback()
	{
		return As<ISetUnopenedAreaPullbackT>();
	}

	public static IGmCommand_UnionUnion FromISetUnopenedAreaPullback(ISetUnopenedAreaPullbackT _isetunopenedareapullback)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISetUnopenedAreaPullback,
			Value = _isetunopenedareapullback
		};
	}

	public ITeleportToPosT AsITeleportToPos()
	{
		return As<ITeleportToPosT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToPos(ITeleportToPosT _iteleporttopos)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToPos,
			Value = _iteleporttopos
		};
	}

	public ITeleportToPosInWorldT AsITeleportToPosInWorld()
	{
		return As<ITeleportToPosInWorldT>();
	}

	public static IGmCommand_UnionUnion FromITeleportToPosInWorld(ITeleportToPosInWorldT _iteleporttoposinworld)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ITeleportToPosInWorld,
			Value = _iteleporttoposinworld
		};
	}

	public IUnfreezeInstanceLimitT AsIUnfreezeInstanceLimit()
	{
		return As<IUnfreezeInstanceLimitT>();
	}

	public static IGmCommand_UnionUnion FromIUnfreezeInstanceLimit(IUnfreezeInstanceLimitT _iunfreezeinstancelimit)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IUnfreezeInstanceLimit,
			Value = _iunfreezeinstancelimit
		};
	}

	public IUpdateSceneRolesT AsIUpdateSceneRoles()
	{
		return As<IUpdateSceneRolesT>();
	}

	public static IGmCommand_UnionUnion FromIUpdateSceneRoles(IUpdateSceneRolesT _iupdatesceneroles)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IUpdateSceneRoles,
			Value = _iupdatesceneroles
		};
	}

	public IAddAllRoleT AsIAddAllRole()
	{
		return As<IAddAllRoleT>();
	}

	public static IGmCommand_UnionUnion FromIAddAllRole(IAddAllRoleT _iaddallrole)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IAddAllRole,
			Value = _iaddallrole
		};
	}

	public IAddNewRoleT AsIAddNewRole()
	{
		return As<IAddNewRoleT>();
	}

	public static IGmCommand_UnionUnion FromIAddNewRole(IAddNewRoleT _iaddnewrole)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IAddNewRole,
			Value = _iaddnewrole
		};
	}

	public ISetAllRoleToGraduateT AsISetAllRoleToGraduate()
	{
		return As<ISetAllRoleToGraduateT>();
	}

	public static IGmCommand_UnionUnion FromISetAllRoleToGraduate(ISetAllRoleToGraduateT _isetallroletograduate)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISetAllRoleToGraduate,
			Value = _isetallroletograduate
		};
	}

	public IAddAllItemT AsIAddAllItem()
	{
		return As<IAddAllItemT>();
	}

	public static IGmCommand_UnionUnion FromIAddAllItem(IAddAllItemT _iaddallitem)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IAddAllItem,
			Value = _iaddallitem
		};
	}

	public IAddItemT AsIAddItem()
	{
		return As<IAddItemT>();
	}

	public static IGmCommand_UnionUnion FromIAddItem(IAddItemT _iadditem)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IAddItem,
			Value = _iadditem
		};
	}

	public IAddAllPhantomT AsIAddAllPhantom()
	{
		return As<IAddAllPhantomT>();
	}

	public static IGmCommand_UnionUnion FromIAddAllPhantom(IAddAllPhantomT _iaddallphantom)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IAddAllPhantom,
			Value = _iaddallphantom
		};
	}

	public IGetAllGraduatedPhantomT AsIGetAllGraduatedPhantom()
	{
		return As<IGetAllGraduatedPhantomT>();
	}

	public static IGmCommand_UnionUnion FromIGetAllGraduatedPhantom(IGetAllGraduatedPhantomT _igetallgraduatedphantom)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGetAllGraduatedPhantom,
			Value = _igetallgraduatedphantom
		};
	}

	public IGetAllGraduatedWeaponT AsIGetAllGraduatedWeapon()
	{
		return As<IGetAllGraduatedWeaponT>();
	}

	public static IGmCommand_UnionUnion FromIGetAllGraduatedWeapon(IGetAllGraduatedWeaponT _igetallgraduatedweapon)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGetAllGraduatedWeapon,
			Value = _igetallgraduatedweapon
		};
	}

	public ISetEquippedWeaponToGraduateT AsISetEquippedWeaponToGraduate()
	{
		return As<ISetEquippedWeaponToGraduateT>();
	}

	public static IGmCommand_UnionUnion FromISetEquippedWeaponToGraduate(ISetEquippedWeaponToGraduateT _isetequippedweapontograduate)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISetEquippedWeaponToGraduate,
			Value = _isetequippedweapontograduate
		};
	}

	public IEquipGraduatedWeaponToTeamT AsIEquipGraduatedWeaponToTeam()
	{
		return As<IEquipGraduatedWeaponToTeamT>();
	}

	public static IGmCommand_UnionUnion FromIEquipGraduatedWeaponToTeam(IEquipGraduatedWeaponToTeamT _iequipgraduatedweapontoteam)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IEquipGraduatedWeaponToTeam,
			Value = _iequipgraduatedweapontoteam
		};
	}

	public IExecuteActionListT AsIExecuteActionList()
	{
		return As<IExecuteActionListT>();
	}

	public static IGmCommand_UnionUnion FromIExecuteActionList(IExecuteActionListT _iexecuteactionlist)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IExecuteActionList,
			Value = _iexecuteactionlist
		};
	}

	public IOpenBackLoginViewT AsIOpenBackLoginView()
	{
		return As<IOpenBackLoginViewT>();
	}

	public static IGmCommand_UnionUnion FromIOpenBackLoginView(IOpenBackLoginViewT _iopenbackloginview)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IOpenBackLoginView,
			Value = _iopenbackloginview
		};
	}

	public ISavePlayerDataT AsISavePlayerData()
	{
		return As<ISavePlayerDataT>();
	}

	public static IGmCommand_UnionUnion FromISavePlayerData(ISavePlayerDataT _isaveplayerdata)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISavePlayerData,
			Value = _isaveplayerdata
		};
	}

	public IBrokenRockHotFixT AsIBrokenRockHotFix()
	{
		return As<IBrokenRockHotFixT>();
	}

	public static IGmCommand_UnionUnion FromIBrokenRockHotFix(IBrokenRockHotFixT _ibrokenrockhotfix)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IBrokenRockHotFix,
			Value = _ibrokenrockhotfix
		};
	}

	public ISetVarT AsISetVar()
	{
		return As<ISetVarT>();
	}

	public static IGmCommand_UnionUnion FromISetVar(ISetVarT _isetvar)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ISetVar,
			Value = _isetvar
		};
	}

	public IGoToNodeT AsIGoToNode()
	{
		return As<IGoToNodeT>();
	}

	public static IGmCommand_UnionUnion FromIGoToNode(IGoToNodeT _igotonode)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IGoToNode,
			Value = _igotonode
		};
	}

	public ICustomTextGmT AsICustomTextGm()
	{
		return As<ICustomTextGmT>();
	}

	public static IGmCommand_UnionUnion FromICustomTextGm(ICustomTextGmT _icustomtextgm)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.ICustomTextGm,
			Value = _icustomtextgm
		};
	}

	public IStartCombatOperationCaptureT AsIStartCombatOperationCapture()
	{
		return As<IStartCombatOperationCaptureT>();
	}

	public static IGmCommand_UnionUnion FromIStartCombatOperationCapture(IStartCombatOperationCaptureT _istartcombatoperationcapture)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IStartCombatOperationCapture,
			Value = _istartcombatoperationcapture
		};
	}

	public IStopCombatOperationCaptureT AsIStopCombatOperationCapture()
	{
		return As<IStopCombatOperationCaptureT>();
	}

	public static IGmCommand_UnionUnion FromIStopCombatOperationCapture(IStopCombatOperationCaptureT _istopcombatoperationcapture)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IStopCombatOperationCapture,
			Value = _istopcombatoperationcapture
		};
	}

	public IRecordCombatOperationCaptureCheckpointT AsIRecordCombatOperationCaptureCheckpoint()
	{
		return As<IRecordCombatOperationCaptureCheckpointT>();
	}

	public static IGmCommand_UnionUnion FromIRecordCombatOperationCaptureCheckpoint(IRecordCombatOperationCaptureCheckpointT _irecordcombatoperationcapturecheckpoint)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IRecordCombatOperationCaptureCheckpoint,
			Value = _irecordcombatoperationcapturecheckpoint
		};
	}

	public IStartCombatOperationReplayT AsIStartCombatOperationReplay()
	{
		return As<IStartCombatOperationReplayT>();
	}

	public static IGmCommand_UnionUnion FromIStartCombatOperationReplay(IStartCombatOperationReplayT _istartcombatoperationreplay)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IStartCombatOperationReplay,
			Value = _istartcombatoperationreplay
		};
	}

	public IStopCombatOperationReplayT AsIStopCombatOperationReplay()
	{
		return As<IStopCombatOperationReplayT>();
	}

	public static IGmCommand_UnionUnion FromIStopCombatOperationReplay(IStopCombatOperationReplayT _istopcombatoperationreplay)
	{
		return new IGmCommand_UnionUnion
		{
			Type = IGmCommand_Union.IStopCombatOperationReplay,
			Value = _istopcombatoperationreplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGmCommand_UnionUnion _o)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGmCommand_Union.IGmCommand => IGmCommand.Pack(builder, _o.AsIGmCommand()).Value, 
			IGmCommand_Union.ISkipToLevelPlayNode => ISkipToLevelPlayNode.Pack(builder, _o.AsISkipToLevelPlayNode()).Value, 
			IGmCommand_Union.IFinishCurrentLevelPlayNode => IFinishCurrentLevelPlayNode.Pack(builder, _o.AsIFinishCurrentLevelPlayNode()).Value, 
			IGmCommand_Union.ITeleportToCurLevelPlayTrackPosition => ITeleportToCurLevelPlayTrackPosition.Pack(builder, _o.AsITeleportToCurLevelPlayTrackPosition()).Value, 
			IGmCommand_Union.IGmSetLevelPlaySwitchForce => IGmSetLevelPlaySwitchForce.Pack(builder, _o.AsIGmSetLevelPlaySwitchForce()).Value, 
			IGmCommand_Union.IGmSetLevelPlayUpdateForce => IGmSetLevelPlayUpdateForce.Pack(builder, _o.AsIGmSetLevelPlayUpdateForce()).Value, 
			IGmCommand_Union.ITeleportToLevelPlayCenter => ITeleportToLevelPlayCenter.Pack(builder, _o.AsITeleportToLevelPlayCenter()).Value, 
			IGmCommand_Union.ISkipToQuestNode => ISkipToQuestNode.Pack(builder, _o.AsISkipToQuestNode()).Value, 
			IGmCommand_Union.IFinishCurrentTrackQuestNode => IFinishCurrentTrackQuestNode.Pack(builder, _o.AsIFinishCurrentTrackQuestNode()).Value, 
			IGmCommand_Union.ITeleportToCurQuestTrackPosition => ITeleportToCurQuestTrackPosition.Pack(builder, _o.AsITeleportToCurQuestTrackPosition()).Value, 
			IGmCommand_Union.IAcceptQuest => IAcceptQuest.Pack(builder, _o.AsIAcceptQuest()).Value, 
			IGmCommand_Union.IUnlockQuest => IUnlockQuest.Pack(builder, _o.AsIUnlockQuest()).Value, 
			IGmCommand_Union.IPlayFlowForGm => IPlayFlowForGm.Pack(builder, _o.AsIPlayFlowForGm()).Value, 
			IGmCommand_Union.ISkipToInstanceDungeonNode => ISkipToInstanceDungeonNode.Pack(builder, _o.AsISkipToInstanceDungeonNode()).Value, 
			IGmCommand_Union.IFinishCurTrackDungeonNode => IFinishCurTrackDungeonNode.Pack(builder, _o.AsIFinishCurTrackDungeonNode()).Value, 
			IGmCommand_Union.ITeleportToCurDungeonTrackPosition => ITeleportToCurDungeonTrackPosition.Pack(builder, _o.AsITeleportToCurDungeonTrackPosition()).Value, 
			IGmCommand_Union.IResetCurrentDungeon => IResetCurrentDungeon.Pack(builder, _o.AsIResetCurrentDungeon()).Value, 
			IGmCommand_Union.IExitDungeonInGm => IExitDungeonInGm.Pack(builder, _o.AsIExitDungeonInGm()).Value, 
			IGmCommand_Union.IGmRoguelikeStartInGm => IGmRoguelikeStartInGm.Pack(builder, _o.AsIGmRoguelikeStartInGm()).Value, 
			IGmCommand_Union.IGmGotoRogueRoomInGm => IGmGotoRogueRoomInGm.Pack(builder, _o.AsIGmGotoRogueRoomInGm()).Value, 
			IGmCommand_Union.IUnlockEntityForGm => IUnlockEntityForGm.Pack(builder, _o.AsIUnlockEntityForGm()).Value, 
			IGmCommand_Union.ITeleportToEntity => ITeleportToEntity.Pack(builder, _o.AsITeleportToEntity()).Value, 
			IGmCommand_Union.IGmTeleportToEntity => IGmTeleportToEntity.Pack(builder, _o.AsIGmTeleportToEntity()).Value, 
			IGmCommand_Union.IOpenDungeonEntrance => IOpenDungeonEntrance.Pack(builder, _o.AsIOpenDungeonEntrance()).Value, 
			IGmCommand_Union.IShowTipsView => IShowTipsView.Pack(builder, _o.AsIShowTipsView()).Value, 
			IGmCommand_Union.IShieldGuide => IShieldGuide.Pack(builder, _o.AsIShieldGuide()).Value, 
			IGmCommand_Union.IOpenFunc => IOpenFunc.Pack(builder, _o.AsIOpenFunc()).Value, 
			IGmCommand_Union.ISetTime => ISetTime.Pack(builder, _o.AsISetTime()).Value, 
			IGmCommand_Union.IUnlockAllExploreSkill => IUnlockAllExploreSkill.Pack(builder, _o.AsIUnlockAllExploreSkill()).Value, 
			IGmCommand_Union.IActivateTeleport => IActivateTeleport.Pack(builder, _o.AsIActivateTeleport()).Value, 
			IGmCommand_Union.ISetUnopenedAreaPullback => ISetUnopenedAreaPullback.Pack(builder, _o.AsISetUnopenedAreaPullback()).Value, 
			IGmCommand_Union.ITeleportToPos => ITeleportToPos.Pack(builder, _o.AsITeleportToPos()).Value, 
			IGmCommand_Union.ITeleportToPosInWorld => ITeleportToPosInWorld.Pack(builder, _o.AsITeleportToPosInWorld()).Value, 
			IGmCommand_Union.IUnfreezeInstanceLimit => IUnfreezeInstanceLimit.Pack(builder, _o.AsIUnfreezeInstanceLimit()).Value, 
			IGmCommand_Union.IUpdateSceneRoles => IUpdateSceneRoles.Pack(builder, _o.AsIUpdateSceneRoles()).Value, 
			IGmCommand_Union.IAddAllRole => IAddAllRole.Pack(builder, _o.AsIAddAllRole()).Value, 
			IGmCommand_Union.IAddNewRole => IAddNewRole.Pack(builder, _o.AsIAddNewRole()).Value, 
			IGmCommand_Union.ISetAllRoleToGraduate => ISetAllRoleToGraduate.Pack(builder, _o.AsISetAllRoleToGraduate()).Value, 
			IGmCommand_Union.IAddAllItem => IAddAllItem.Pack(builder, _o.AsIAddAllItem()).Value, 
			IGmCommand_Union.IAddItem => IAddItem.Pack(builder, _o.AsIAddItem()).Value, 
			IGmCommand_Union.IAddAllPhantom => IAddAllPhantom.Pack(builder, _o.AsIAddAllPhantom()).Value, 
			IGmCommand_Union.IGetAllGraduatedPhantom => IGetAllGraduatedPhantom.Pack(builder, _o.AsIGetAllGraduatedPhantom()).Value, 
			IGmCommand_Union.IGetAllGraduatedWeapon => IGetAllGraduatedWeapon.Pack(builder, _o.AsIGetAllGraduatedWeapon()).Value, 
			IGmCommand_Union.ISetEquippedWeaponToGraduate => ISetEquippedWeaponToGraduate.Pack(builder, _o.AsISetEquippedWeaponToGraduate()).Value, 
			IGmCommand_Union.IEquipGraduatedWeaponToTeam => IEquipGraduatedWeaponToTeam.Pack(builder, _o.AsIEquipGraduatedWeaponToTeam()).Value, 
			IGmCommand_Union.IExecuteActionList => IExecuteActionList.Pack(builder, _o.AsIExecuteActionList()).Value, 
			IGmCommand_Union.IOpenBackLoginView => IOpenBackLoginView.Pack(builder, _o.AsIOpenBackLoginView()).Value, 
			IGmCommand_Union.ISavePlayerData => ISavePlayerData.Pack(builder, _o.AsISavePlayerData()).Value, 
			IGmCommand_Union.IBrokenRockHotFix => IBrokenRockHotFix.Pack(builder, _o.AsIBrokenRockHotFix()).Value, 
			IGmCommand_Union.ISetVar => ISetVar.Pack(builder, _o.AsISetVar()).Value, 
			IGmCommand_Union.IGoToNode => IGoToNode.Pack(builder, _o.AsIGoToNode()).Value, 
			IGmCommand_Union.ICustomTextGm => ICustomTextGm.Pack(builder, _o.AsICustomTextGm()).Value, 
			IGmCommand_Union.IStartCombatOperationCapture => IStartCombatOperationCapture.Pack(builder, _o.AsIStartCombatOperationCapture()).Value, 
			IGmCommand_Union.IStopCombatOperationCapture => IStopCombatOperationCapture.Pack(builder, _o.AsIStopCombatOperationCapture()).Value, 
			IGmCommand_Union.IRecordCombatOperationCaptureCheckpoint => IRecordCombatOperationCaptureCheckpoint.Pack(builder, _o.AsIRecordCombatOperationCaptureCheckpoint()).Value, 
			IGmCommand_Union.IStartCombatOperationReplay => IStartCombatOperationReplay.Pack(builder, _o.AsIStartCombatOperationReplay()).Value, 
			IGmCommand_Union.IStopCombatOperationReplay => IStopCombatOperationReplay.Pack(builder, _o.AsIStopCombatOperationReplay()).Value, 
			_ => 0, 
		};
	}
}
