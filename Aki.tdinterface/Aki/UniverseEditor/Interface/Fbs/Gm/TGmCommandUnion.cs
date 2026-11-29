using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class TGmCommandUnion
{
	public TGmCommand Type { get; set; }

	public object Value { get; set; }

	public TGmCommandUnion()
	{
		Type = TGmCommand.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAcceptQuestT AsIAcceptQuest()
	{
		return As<IAcceptQuestT>();
	}

	public static TGmCommandUnion FromIAcceptQuest(IAcceptQuestT _iacceptquest)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IAcceptQuest,
			Value = _iacceptquest
		};
	}

	public IActivateTeleportT AsIActivateTeleport()
	{
		return As<IActivateTeleportT>();
	}

	public static TGmCommandUnion FromIActivateTeleport(IActivateTeleportT _iactivateteleport)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IActivateTeleport,
			Value = _iactivateteleport
		};
	}

	public IAddAllItemT AsIAddAllItem()
	{
		return As<IAddAllItemT>();
	}

	public static TGmCommandUnion FromIAddAllItem(IAddAllItemT _iaddallitem)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IAddAllItem,
			Value = _iaddallitem
		};
	}

	public IAddAllPhantomT AsIAddAllPhantom()
	{
		return As<IAddAllPhantomT>();
	}

	public static TGmCommandUnion FromIAddAllPhantom(IAddAllPhantomT _iaddallphantom)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IAddAllPhantom,
			Value = _iaddallphantom
		};
	}

	public IAddAllRoleT AsIAddAllRole()
	{
		return As<IAddAllRoleT>();
	}

	public static TGmCommandUnion FromIAddAllRole(IAddAllRoleT _iaddallrole)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IAddAllRole,
			Value = _iaddallrole
		};
	}

	public IAddItemT AsIAddItem()
	{
		return As<IAddItemT>();
	}

	public static TGmCommandUnion FromIAddItem(IAddItemT _iadditem)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IAddItem,
			Value = _iadditem
		};
	}

	public IAddNewRoleT AsIAddNewRole()
	{
		return As<IAddNewRoleT>();
	}

	public static TGmCommandUnion FromIAddNewRole(IAddNewRoleT _iaddnewrole)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IAddNewRole,
			Value = _iaddnewrole
		};
	}

	public IBrokenRockHotFixT AsIBrokenRockHotFix()
	{
		return As<IBrokenRockHotFixT>();
	}

	public static TGmCommandUnion FromIBrokenRockHotFix(IBrokenRockHotFixT _ibrokenrockhotfix)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IBrokenRockHotFix,
			Value = _ibrokenrockhotfix
		};
	}

	public ICustomTextGmT AsICustomTextGm()
	{
		return As<ICustomTextGmT>();
	}

	public static TGmCommandUnion FromICustomTextGm(ICustomTextGmT _icustomtextgm)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ICustomTextGm,
			Value = _icustomtextgm
		};
	}

	public IEquipGraduatedWeaponToTeamT AsIEquipGraduatedWeaponToTeam()
	{
		return As<IEquipGraduatedWeaponToTeamT>();
	}

	public static TGmCommandUnion FromIEquipGraduatedWeaponToTeam(IEquipGraduatedWeaponToTeamT _iequipgraduatedweapontoteam)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IEquipGraduatedWeaponToTeam,
			Value = _iequipgraduatedweapontoteam
		};
	}

	public IExecuteActionListT AsIExecuteActionList()
	{
		return As<IExecuteActionListT>();
	}

	public static TGmCommandUnion FromIExecuteActionList(IExecuteActionListT _iexecuteactionlist)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IExecuteActionList,
			Value = _iexecuteactionlist
		};
	}

	public IExitDungeonInGmT AsIExitDungeonInGm()
	{
		return As<IExitDungeonInGmT>();
	}

	public static TGmCommandUnion FromIExitDungeonInGm(IExitDungeonInGmT _iexitdungeoningm)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IExitDungeonInGm,
			Value = _iexitdungeoningm
		};
	}

	public IFinishCurrentLevelPlayNodeT AsIFinishCurrentLevelPlayNode()
	{
		return As<IFinishCurrentLevelPlayNodeT>();
	}

	public static TGmCommandUnion FromIFinishCurrentLevelPlayNode(IFinishCurrentLevelPlayNodeT _ifinishcurrentlevelplaynode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IFinishCurrentLevelPlayNode,
			Value = _ifinishcurrentlevelplaynode
		};
	}

	public IFinishCurrentTrackQuestNodeT AsIFinishCurrentTrackQuestNode()
	{
		return As<IFinishCurrentTrackQuestNodeT>();
	}

	public static TGmCommandUnion FromIFinishCurrentTrackQuestNode(IFinishCurrentTrackQuestNodeT _ifinishcurrenttrackquestnode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IFinishCurrentTrackQuestNode,
			Value = _ifinishcurrenttrackquestnode
		};
	}

	public IFinishCurTrackDungeonNodeT AsIFinishCurTrackDungeonNode()
	{
		return As<IFinishCurTrackDungeonNodeT>();
	}

	public static TGmCommandUnion FromIFinishCurTrackDungeonNode(IFinishCurTrackDungeonNodeT _ifinishcurtrackdungeonnode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IFinishCurTrackDungeonNode,
			Value = _ifinishcurtrackdungeonnode
		};
	}

	public IGetAllGraduatedPhantomT AsIGetAllGraduatedPhantom()
	{
		return As<IGetAllGraduatedPhantomT>();
	}

	public static TGmCommandUnion FromIGetAllGraduatedPhantom(IGetAllGraduatedPhantomT _igetallgraduatedphantom)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGetAllGraduatedPhantom,
			Value = _igetallgraduatedphantom
		};
	}

	public IGetAllGraduatedWeaponT AsIGetAllGraduatedWeapon()
	{
		return As<IGetAllGraduatedWeaponT>();
	}

	public static TGmCommandUnion FromIGetAllGraduatedWeapon(IGetAllGraduatedWeaponT _igetallgraduatedweapon)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGetAllGraduatedWeapon,
			Value = _igetallgraduatedweapon
		};
	}

	public IGmGotoRogueRoomInGmT AsIGmGotoRogueRoomInGm()
	{
		return As<IGmGotoRogueRoomInGmT>();
	}

	public static TGmCommandUnion FromIGmGotoRogueRoomInGm(IGmGotoRogueRoomInGmT _igmgotorogueroomingm)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGmGotoRogueRoomInGm,
			Value = _igmgotorogueroomingm
		};
	}

	public IGmRoguelikeStartInGmT AsIGmRoguelikeStartInGm()
	{
		return As<IGmRoguelikeStartInGmT>();
	}

	public static TGmCommandUnion FromIGmRoguelikeStartInGm(IGmRoguelikeStartInGmT _igmroguelikestartingm)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGmRoguelikeStartInGm,
			Value = _igmroguelikestartingm
		};
	}

	public IGmSetLevelPlaySwitchForceT AsIGmSetLevelPlaySwitchForce()
	{
		return As<IGmSetLevelPlaySwitchForceT>();
	}

	public static TGmCommandUnion FromIGmSetLevelPlaySwitchForce(IGmSetLevelPlaySwitchForceT _igmsetlevelplayswitchforce)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGmSetLevelPlaySwitchForce,
			Value = _igmsetlevelplayswitchforce
		};
	}

	public IGmSetLevelPlayUpdateForceT AsIGmSetLevelPlayUpdateForce()
	{
		return As<IGmSetLevelPlayUpdateForceT>();
	}

	public static TGmCommandUnion FromIGmSetLevelPlayUpdateForce(IGmSetLevelPlayUpdateForceT _igmsetlevelplayupdateforce)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGmSetLevelPlayUpdateForce,
			Value = _igmsetlevelplayupdateforce
		};
	}

	public IGmTeleportToEntityT AsIGmTeleportToEntity()
	{
		return As<IGmTeleportToEntityT>();
	}

	public static TGmCommandUnion FromIGmTeleportToEntity(IGmTeleportToEntityT _igmteleporttoentity)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGmTeleportToEntity,
			Value = _igmteleporttoentity
		};
	}

	public IGoToNodeT AsIGoToNode()
	{
		return As<IGoToNodeT>();
	}

	public static TGmCommandUnion FromIGoToNode(IGoToNodeT _igotonode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IGoToNode,
			Value = _igotonode
		};
	}

	public IOpenBackLoginViewT AsIOpenBackLoginView()
	{
		return As<IOpenBackLoginViewT>();
	}

	public static TGmCommandUnion FromIOpenBackLoginView(IOpenBackLoginViewT _iopenbackloginview)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IOpenBackLoginView,
			Value = _iopenbackloginview
		};
	}

	public IOpenDungeonEntranceT AsIOpenDungeonEntrance()
	{
		return As<IOpenDungeonEntranceT>();
	}

	public static TGmCommandUnion FromIOpenDungeonEntrance(IOpenDungeonEntranceT _iopendungeonentrance)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IOpenDungeonEntrance,
			Value = _iopendungeonentrance
		};
	}

	public IOpenFuncT AsIOpenFunc()
	{
		return As<IOpenFuncT>();
	}

	public static TGmCommandUnion FromIOpenFunc(IOpenFuncT _iopenfunc)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IOpenFunc,
			Value = _iopenfunc
		};
	}

	public IPlayFlowForGmT AsIPlayFlowForGm()
	{
		return As<IPlayFlowForGmT>();
	}

	public static TGmCommandUnion FromIPlayFlowForGm(IPlayFlowForGmT _iplayflowforgm)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IPlayFlowForGm,
			Value = _iplayflowforgm
		};
	}

	public IRecordCombatOperationCaptureCheckpointT AsIRecordCombatOperationCaptureCheckpoint()
	{
		return As<IRecordCombatOperationCaptureCheckpointT>();
	}

	public static TGmCommandUnion FromIRecordCombatOperationCaptureCheckpoint(IRecordCombatOperationCaptureCheckpointT _irecordcombatoperationcapturecheckpoint)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IRecordCombatOperationCaptureCheckpoint,
			Value = _irecordcombatoperationcapturecheckpoint
		};
	}

	public IResetCurrentDungeonT AsIResetCurrentDungeon()
	{
		return As<IResetCurrentDungeonT>();
	}

	public static TGmCommandUnion FromIResetCurrentDungeon(IResetCurrentDungeonT _iresetcurrentdungeon)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IResetCurrentDungeon,
			Value = _iresetcurrentdungeon
		};
	}

	public ISavePlayerDataT AsISavePlayerData()
	{
		return As<ISavePlayerDataT>();
	}

	public static TGmCommandUnion FromISavePlayerData(ISavePlayerDataT _isaveplayerdata)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISavePlayerData,
			Value = _isaveplayerdata
		};
	}

	public ISetAllRoleToGraduateT AsISetAllRoleToGraduate()
	{
		return As<ISetAllRoleToGraduateT>();
	}

	public static TGmCommandUnion FromISetAllRoleToGraduate(ISetAllRoleToGraduateT _isetallroletograduate)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISetAllRoleToGraduate,
			Value = _isetallroletograduate
		};
	}

	public ISetEquippedWeaponToGraduateT AsISetEquippedWeaponToGraduate()
	{
		return As<ISetEquippedWeaponToGraduateT>();
	}

	public static TGmCommandUnion FromISetEquippedWeaponToGraduate(ISetEquippedWeaponToGraduateT _isetequippedweapontograduate)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISetEquippedWeaponToGraduate,
			Value = _isetequippedweapontograduate
		};
	}

	public ISetTimeT AsISetTime()
	{
		return As<ISetTimeT>();
	}

	public static TGmCommandUnion FromISetTime(ISetTimeT _isettime)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISetTime,
			Value = _isettime
		};
	}

	public ISetUnopenedAreaPullbackT AsISetUnopenedAreaPullback()
	{
		return As<ISetUnopenedAreaPullbackT>();
	}

	public static TGmCommandUnion FromISetUnopenedAreaPullback(ISetUnopenedAreaPullbackT _isetunopenedareapullback)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISetUnopenedAreaPullback,
			Value = _isetunopenedareapullback
		};
	}

	public ISetVarT AsISetVar()
	{
		return As<ISetVarT>();
	}

	public static TGmCommandUnion FromISetVar(ISetVarT _isetvar)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISetVar,
			Value = _isetvar
		};
	}

	public IShieldGuideT AsIShieldGuide()
	{
		return As<IShieldGuideT>();
	}

	public static TGmCommandUnion FromIShieldGuide(IShieldGuideT _ishieldguide)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IShieldGuide,
			Value = _ishieldguide
		};
	}

	public IShowTipsViewT AsIShowTipsView()
	{
		return As<IShowTipsViewT>();
	}

	public static TGmCommandUnion FromIShowTipsView(IShowTipsViewT _ishowtipsview)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IShowTipsView,
			Value = _ishowtipsview
		};
	}

	public ISkipToInstanceDungeonNodeT AsISkipToInstanceDungeonNode()
	{
		return As<ISkipToInstanceDungeonNodeT>();
	}

	public static TGmCommandUnion FromISkipToInstanceDungeonNode(ISkipToInstanceDungeonNodeT _iskiptoinstancedungeonnode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISkipToInstanceDungeonNode,
			Value = _iskiptoinstancedungeonnode
		};
	}

	public ISkipToLevelPlayNodeT AsISkipToLevelPlayNode()
	{
		return As<ISkipToLevelPlayNodeT>();
	}

	public static TGmCommandUnion FromISkipToLevelPlayNode(ISkipToLevelPlayNodeT _iskiptolevelplaynode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISkipToLevelPlayNode,
			Value = _iskiptolevelplaynode
		};
	}

	public ISkipToQuestNodeT AsISkipToQuestNode()
	{
		return As<ISkipToQuestNodeT>();
	}

	public static TGmCommandUnion FromISkipToQuestNode(ISkipToQuestNodeT _iskiptoquestnode)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ISkipToQuestNode,
			Value = _iskiptoquestnode
		};
	}

	public IStartCombatOperationCaptureT AsIStartCombatOperationCapture()
	{
		return As<IStartCombatOperationCaptureT>();
	}

	public static TGmCommandUnion FromIStartCombatOperationCapture(IStartCombatOperationCaptureT _istartcombatoperationcapture)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IStartCombatOperationCapture,
			Value = _istartcombatoperationcapture
		};
	}

	public IStartCombatOperationReplayT AsIStartCombatOperationReplay()
	{
		return As<IStartCombatOperationReplayT>();
	}

	public static TGmCommandUnion FromIStartCombatOperationReplay(IStartCombatOperationReplayT _istartcombatoperationreplay)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IStartCombatOperationReplay,
			Value = _istartcombatoperationreplay
		};
	}

	public IStopCombatOperationCaptureT AsIStopCombatOperationCapture()
	{
		return As<IStopCombatOperationCaptureT>();
	}

	public static TGmCommandUnion FromIStopCombatOperationCapture(IStopCombatOperationCaptureT _istopcombatoperationcapture)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IStopCombatOperationCapture,
			Value = _istopcombatoperationcapture
		};
	}

	public IStopCombatOperationReplayT AsIStopCombatOperationReplay()
	{
		return As<IStopCombatOperationReplayT>();
	}

	public static TGmCommandUnion FromIStopCombatOperationReplay(IStopCombatOperationReplayT _istopcombatoperationreplay)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IStopCombatOperationReplay,
			Value = _istopcombatoperationreplay
		};
	}

	public ITeleportToCurDungeonTrackPositionT AsITeleportToCurDungeonTrackPosition()
	{
		return As<ITeleportToCurDungeonTrackPositionT>();
	}

	public static TGmCommandUnion FromITeleportToCurDungeonTrackPosition(ITeleportToCurDungeonTrackPositionT _iteleporttocurdungeontrackposition)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToCurDungeonTrackPosition,
			Value = _iteleporttocurdungeontrackposition
		};
	}

	public ITeleportToCurLevelPlayTrackPositionT AsITeleportToCurLevelPlayTrackPosition()
	{
		return As<ITeleportToCurLevelPlayTrackPositionT>();
	}

	public static TGmCommandUnion FromITeleportToCurLevelPlayTrackPosition(ITeleportToCurLevelPlayTrackPositionT _iteleporttocurlevelplaytrackposition)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToCurLevelPlayTrackPosition,
			Value = _iteleporttocurlevelplaytrackposition
		};
	}

	public ITeleportToCurQuestTrackPositionT AsITeleportToCurQuestTrackPosition()
	{
		return As<ITeleportToCurQuestTrackPositionT>();
	}

	public static TGmCommandUnion FromITeleportToCurQuestTrackPosition(ITeleportToCurQuestTrackPositionT _iteleporttocurquesttrackposition)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToCurQuestTrackPosition,
			Value = _iteleporttocurquesttrackposition
		};
	}

	public ITeleportToEntityT AsITeleportToEntity()
	{
		return As<ITeleportToEntityT>();
	}

	public static TGmCommandUnion FromITeleportToEntity(ITeleportToEntityT _iteleporttoentity)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToEntity,
			Value = _iteleporttoentity
		};
	}

	public ITeleportToLevelPlayCenterT AsITeleportToLevelPlayCenter()
	{
		return As<ITeleportToLevelPlayCenterT>();
	}

	public static TGmCommandUnion FromITeleportToLevelPlayCenter(ITeleportToLevelPlayCenterT _iteleporttolevelplaycenter)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToLevelPlayCenter,
			Value = _iteleporttolevelplaycenter
		};
	}

	public ITeleportToPosT AsITeleportToPos()
	{
		return As<ITeleportToPosT>();
	}

	public static TGmCommandUnion FromITeleportToPos(ITeleportToPosT _iteleporttopos)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToPos,
			Value = _iteleporttopos
		};
	}

	public ITeleportToPosInWorldT AsITeleportToPosInWorld()
	{
		return As<ITeleportToPosInWorldT>();
	}

	public static TGmCommandUnion FromITeleportToPosInWorld(ITeleportToPosInWorldT _iteleporttoposinworld)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.ITeleportToPosInWorld,
			Value = _iteleporttoposinworld
		};
	}

	public IUnfreezeInstanceLimitT AsIUnfreezeInstanceLimit()
	{
		return As<IUnfreezeInstanceLimitT>();
	}

	public static TGmCommandUnion FromIUnfreezeInstanceLimit(IUnfreezeInstanceLimitT _iunfreezeinstancelimit)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IUnfreezeInstanceLimit,
			Value = _iunfreezeinstancelimit
		};
	}

	public IUnlockAllExploreSkillT AsIUnlockAllExploreSkill()
	{
		return As<IUnlockAllExploreSkillT>();
	}

	public static TGmCommandUnion FromIUnlockAllExploreSkill(IUnlockAllExploreSkillT _iunlockallexploreskill)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IUnlockAllExploreSkill,
			Value = _iunlockallexploreskill
		};
	}

	public IUnlockEntityForGmT AsIUnlockEntityForGm()
	{
		return As<IUnlockEntityForGmT>();
	}

	public static TGmCommandUnion FromIUnlockEntityForGm(IUnlockEntityForGmT _iunlockentityforgm)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IUnlockEntityForGm,
			Value = _iunlockentityforgm
		};
	}

	public IUnlockQuestT AsIUnlockQuest()
	{
		return As<IUnlockQuestT>();
	}

	public static TGmCommandUnion FromIUnlockQuest(IUnlockQuestT _iunlockquest)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IUnlockQuest,
			Value = _iunlockquest
		};
	}

	public IUpdateSceneRolesT AsIUpdateSceneRoles()
	{
		return As<IUpdateSceneRolesT>();
	}

	public static TGmCommandUnion FromIUpdateSceneRoles(IUpdateSceneRolesT _iupdatesceneroles)
	{
		return new TGmCommandUnion
		{
			Type = TGmCommand.IUpdateSceneRoles,
			Value = _iupdatesceneroles
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGmCommandUnion _o)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGmCommand.IAcceptQuest => IAcceptQuest.Pack(builder, _o.AsIAcceptQuest()).Value, 
			TGmCommand.IActivateTeleport => IActivateTeleport.Pack(builder, _o.AsIActivateTeleport()).Value, 
			TGmCommand.IAddAllItem => IAddAllItem.Pack(builder, _o.AsIAddAllItem()).Value, 
			TGmCommand.IAddAllPhantom => IAddAllPhantom.Pack(builder, _o.AsIAddAllPhantom()).Value, 
			TGmCommand.IAddAllRole => IAddAllRole.Pack(builder, _o.AsIAddAllRole()).Value, 
			TGmCommand.IAddItem => IAddItem.Pack(builder, _o.AsIAddItem()).Value, 
			TGmCommand.IAddNewRole => IAddNewRole.Pack(builder, _o.AsIAddNewRole()).Value, 
			TGmCommand.IBrokenRockHotFix => IBrokenRockHotFix.Pack(builder, _o.AsIBrokenRockHotFix()).Value, 
			TGmCommand.ICustomTextGm => ICustomTextGm.Pack(builder, _o.AsICustomTextGm()).Value, 
			TGmCommand.IEquipGraduatedWeaponToTeam => IEquipGraduatedWeaponToTeam.Pack(builder, _o.AsIEquipGraduatedWeaponToTeam()).Value, 
			TGmCommand.IExecuteActionList => IExecuteActionList.Pack(builder, _o.AsIExecuteActionList()).Value, 
			TGmCommand.IExitDungeonInGm => IExitDungeonInGm.Pack(builder, _o.AsIExitDungeonInGm()).Value, 
			TGmCommand.IFinishCurrentLevelPlayNode => IFinishCurrentLevelPlayNode.Pack(builder, _o.AsIFinishCurrentLevelPlayNode()).Value, 
			TGmCommand.IFinishCurrentTrackQuestNode => IFinishCurrentTrackQuestNode.Pack(builder, _o.AsIFinishCurrentTrackQuestNode()).Value, 
			TGmCommand.IFinishCurTrackDungeonNode => IFinishCurTrackDungeonNode.Pack(builder, _o.AsIFinishCurTrackDungeonNode()).Value, 
			TGmCommand.IGetAllGraduatedPhantom => IGetAllGraduatedPhantom.Pack(builder, _o.AsIGetAllGraduatedPhantom()).Value, 
			TGmCommand.IGetAllGraduatedWeapon => IGetAllGraduatedWeapon.Pack(builder, _o.AsIGetAllGraduatedWeapon()).Value, 
			TGmCommand.IGmGotoRogueRoomInGm => IGmGotoRogueRoomInGm.Pack(builder, _o.AsIGmGotoRogueRoomInGm()).Value, 
			TGmCommand.IGmRoguelikeStartInGm => IGmRoguelikeStartInGm.Pack(builder, _o.AsIGmRoguelikeStartInGm()).Value, 
			TGmCommand.IGmSetLevelPlaySwitchForce => IGmSetLevelPlaySwitchForce.Pack(builder, _o.AsIGmSetLevelPlaySwitchForce()).Value, 
			TGmCommand.IGmSetLevelPlayUpdateForce => IGmSetLevelPlayUpdateForce.Pack(builder, _o.AsIGmSetLevelPlayUpdateForce()).Value, 
			TGmCommand.IGmTeleportToEntity => IGmTeleportToEntity.Pack(builder, _o.AsIGmTeleportToEntity()).Value, 
			TGmCommand.IGoToNode => IGoToNode.Pack(builder, _o.AsIGoToNode()).Value, 
			TGmCommand.IOpenBackLoginView => IOpenBackLoginView.Pack(builder, _o.AsIOpenBackLoginView()).Value, 
			TGmCommand.IOpenDungeonEntrance => IOpenDungeonEntrance.Pack(builder, _o.AsIOpenDungeonEntrance()).Value, 
			TGmCommand.IOpenFunc => IOpenFunc.Pack(builder, _o.AsIOpenFunc()).Value, 
			TGmCommand.IPlayFlowForGm => IPlayFlowForGm.Pack(builder, _o.AsIPlayFlowForGm()).Value, 
			TGmCommand.IRecordCombatOperationCaptureCheckpoint => IRecordCombatOperationCaptureCheckpoint.Pack(builder, _o.AsIRecordCombatOperationCaptureCheckpoint()).Value, 
			TGmCommand.IResetCurrentDungeon => IResetCurrentDungeon.Pack(builder, _o.AsIResetCurrentDungeon()).Value, 
			TGmCommand.ISavePlayerData => ISavePlayerData.Pack(builder, _o.AsISavePlayerData()).Value, 
			TGmCommand.ISetAllRoleToGraduate => ISetAllRoleToGraduate.Pack(builder, _o.AsISetAllRoleToGraduate()).Value, 
			TGmCommand.ISetEquippedWeaponToGraduate => ISetEquippedWeaponToGraduate.Pack(builder, _o.AsISetEquippedWeaponToGraduate()).Value, 
			TGmCommand.ISetTime => ISetTime.Pack(builder, _o.AsISetTime()).Value, 
			TGmCommand.ISetUnopenedAreaPullback => ISetUnopenedAreaPullback.Pack(builder, _o.AsISetUnopenedAreaPullback()).Value, 
			TGmCommand.ISetVar => ISetVar.Pack(builder, _o.AsISetVar()).Value, 
			TGmCommand.IShieldGuide => IShieldGuide.Pack(builder, _o.AsIShieldGuide()).Value, 
			TGmCommand.IShowTipsView => IShowTipsView.Pack(builder, _o.AsIShowTipsView()).Value, 
			TGmCommand.ISkipToInstanceDungeonNode => ISkipToInstanceDungeonNode.Pack(builder, _o.AsISkipToInstanceDungeonNode()).Value, 
			TGmCommand.ISkipToLevelPlayNode => ISkipToLevelPlayNode.Pack(builder, _o.AsISkipToLevelPlayNode()).Value, 
			TGmCommand.ISkipToQuestNode => ISkipToQuestNode.Pack(builder, _o.AsISkipToQuestNode()).Value, 
			TGmCommand.IStartCombatOperationCapture => IStartCombatOperationCapture.Pack(builder, _o.AsIStartCombatOperationCapture()).Value, 
			TGmCommand.IStartCombatOperationReplay => IStartCombatOperationReplay.Pack(builder, _o.AsIStartCombatOperationReplay()).Value, 
			TGmCommand.IStopCombatOperationCapture => IStopCombatOperationCapture.Pack(builder, _o.AsIStopCombatOperationCapture()).Value, 
			TGmCommand.IStopCombatOperationReplay => IStopCombatOperationReplay.Pack(builder, _o.AsIStopCombatOperationReplay()).Value, 
			TGmCommand.ITeleportToCurDungeonTrackPosition => ITeleportToCurDungeonTrackPosition.Pack(builder, _o.AsITeleportToCurDungeonTrackPosition()).Value, 
			TGmCommand.ITeleportToCurLevelPlayTrackPosition => ITeleportToCurLevelPlayTrackPosition.Pack(builder, _o.AsITeleportToCurLevelPlayTrackPosition()).Value, 
			TGmCommand.ITeleportToCurQuestTrackPosition => ITeleportToCurQuestTrackPosition.Pack(builder, _o.AsITeleportToCurQuestTrackPosition()).Value, 
			TGmCommand.ITeleportToEntity => ITeleportToEntity.Pack(builder, _o.AsITeleportToEntity()).Value, 
			TGmCommand.ITeleportToLevelPlayCenter => ITeleportToLevelPlayCenter.Pack(builder, _o.AsITeleportToLevelPlayCenter()).Value, 
			TGmCommand.ITeleportToPos => ITeleportToPos.Pack(builder, _o.AsITeleportToPos()).Value, 
			TGmCommand.ITeleportToPosInWorld => ITeleportToPosInWorld.Pack(builder, _o.AsITeleportToPosInWorld()).Value, 
			TGmCommand.IUnfreezeInstanceLimit => IUnfreezeInstanceLimit.Pack(builder, _o.AsIUnfreezeInstanceLimit()).Value, 
			TGmCommand.IUnlockAllExploreSkill => IUnlockAllExploreSkill.Pack(builder, _o.AsIUnlockAllExploreSkill()).Value, 
			TGmCommand.IUnlockEntityForGm => IUnlockEntityForGm.Pack(builder, _o.AsIUnlockEntityForGm()).Value, 
			TGmCommand.IUnlockQuest => IUnlockQuest.Pack(builder, _o.AsIUnlockQuest()).Value, 
			TGmCommand.IUpdateSceneRoles => IUpdateSceneRoles.Pack(builder, _o.AsIUpdateSceneRoles()).Value, 
			_ => 0, 
		};
	}
}
