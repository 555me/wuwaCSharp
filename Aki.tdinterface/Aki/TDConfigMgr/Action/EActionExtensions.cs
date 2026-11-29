using System;

namespace Aki.TDConfigMgr.Action;

public static class EActionExtensions
{
	public static string ToEnumString(this EAction value)
	{
		return value switch
		{
			EAction.Undefined => "Undefined", 
			EAction.Activate => "Activate", 
			EAction.AccpetCurrentQuest => "AccpetCurrentQuest", 
			EAction.AddFlowInteractOption => "AddFlowInteractOption", 
			EAction.SetTime => "SetTime", 
			EAction.AwakeEntity => "AwakeEntity", 
			EAction.CalculateVar => "CalculateVar", 
			EAction.RandomVar => "RandomVar", 
			EAction.CallByCondition => "CallByCondition", 
			EAction.CallFunction => "CallFunction", 
			EAction.CameraLookAt => "CameraLookAt", 
			EAction.StopCameraLookAt => "StopCameraLookAt", 
			EAction.EnableHostility => "EnableHostility", 
			EAction.ChangeActorState => "ChangeActorState", 
			EAction.ChangeBehaviorState => "ChangeBehaviorState", 
			EAction.ChangeEntityState => "ChangeEntityState", 
			EAction.ChangeNpcPerformState => "ChangeNpcPerformState", 
			EAction.ChangeInteractOptionText => "ChangeInteractOptionText", 
			EAction.ChangeOtherState => "ChangeOtherState", 
			EAction.ChangeRandomState => "ChangeRandomState", 
			EAction.ChangeState => "ChangeState", 
			EAction.Collect => "Collect", 
			EAction.CompleteChildQuest => "CompleteChildQuest", 
			EAction.Destroy => "Destroy", 
			EAction.DestroyAllChild => "DestroyAllChild", 
			EAction.DestroyEntity => "DestroyEntity", 
			EAction.DestroySelf => "DestroySelf", 
			EAction.DoCalculate => "DoCalculate", 
			EAction.EnableFunction => "EnableFunction", 
			EAction.EnableClientFunction => "EnableClientFunction", 
			EAction.FaceToPos => "FaceToPos", 
			EAction.FinishDoInteract => "FinishDoInteract", 
			EAction.FinishState => "FinishState", 
			EAction.FinishTalk => "FinishTalk", 
			EAction.GetItem => "GetItem", 
			EAction.DestroyQuestItem => "DestroyQuestItem", 
			EAction.GuideTrigger => "GuideTrigger", 
			EAction.CompleteGuide => "CompleteGuide", 
			EAction.Invoke => "Invoke", 
			EAction.JumpTalk => "JumpTalk", 
			EAction.Log => "Log", 
			EAction.MoveToPos => "MoveToPos", 
			EAction.MoveWithSpline => "MoveWithSpline", 
			EAction.NewMoveWithSpline => "NewMoveWithSpline", 
			EAction.StopNewMoveWithSpline => "StopNewMoveWithSpline", 
			EAction.CharacterMoveToPoint => "CharacterMoveToPoint", 
			EAction.PlayerMoveToPoint => "PlayerMoveToPoint", 
			EAction.NpcMoveToPoint => "NpcMoveToPoint", 
			EAction.AssistCharacterMoveToPoint => "AssistCharacterMoveToPoint", 
			EAction.OpenSystemBoard => "OpenSystemBoard", 
			EAction.OpenSystemFunction => "OpenSystemFunction", 
			EAction.PlayCustomSequence => "PlayCustomSequence", 
			EAction.PlayerLookAt => "PlayerLookAt", 
			EAction.EntityLookAt => "EntityLookAt", 
			EAction.EntityTurnTo => "EntityTurnTo", 
			EAction.CharacterLookAt => "CharacterLookAt", 
			EAction.PlayFlow => "PlayFlow", 
			EAction.PlayMovie => "PlayMovie", 
			EAction.PlayEffect => "PlayEffect", 
			EAction.PlayEffect2 => "PlayEffect2", 
			EAction.RemoveEffect => "RemoveEffect", 
			EAction.PlayMontage => "PlayMontage", 
			EAction.PlayRegisteredMontage => "PlayRegisteredMontage", 
			EAction.PlaySequenceData => "PlaySequenceData", 
			EAction.PlayerInput => "PlayerInput", 
			EAction.Prompt => "Prompt", 
			EAction.AddPlayBubble => "AddPlayBubble", 
			EAction.PlayBubble => "PlayBubble", 
			EAction.ClearPlayBubble => "ClearPlayBubble", 
			EAction.EnableAI => "EnableAI", 
			EAction.RemoveFlowInteractOption => "RemoveFlowInteractOption", 
			EAction.SendNpcMail => "SendNpcMail", 
			EAction.SetBehaviorIsPaused => "SetBehaviorIsPaused", 
			EAction.SetCameraMode => "SetCameraMode", 
			EAction.SetEntityVisible => "SetEntityVisible", 
			EAction.SetEntityClientVisible => "SetEntityClientVisible", 
			EAction.SetEntityClientVisibleSave => "SetEntityClientVisibleSave", 
			EAction.SetHeadIconVisible => "SetHeadIconVisible", 
			EAction.SetMoveSpeed => "SetMoveSpeed", 
			EAction.SetNumberVar => "SetNumberVar", 
			EAction.SetPlotMode => "SetPlotMode", 
			EAction.SetPos => "SetPos", 
			EAction.SetVar => "SetVar", 
			EAction.SetActorVar => "SetActorVar", 
			EAction.ShowCenterText => "ShowCenterText", 
			EAction.ShowMessage => "ShowMessage", 
			EAction.ShowTalk => "ShowTalk", 
			EAction.ModifySceneUiSubtitle => "ModifySceneUiSubtitle", 
			EAction.SimpleMove => "SimpleMove", 
			EAction.SpawnChild => "SpawnChild", 
			EAction.SpawnEntity => "SpawnEntity", 
			EAction.SyncVarToActorState => "SyncVarToActorState", 
			EAction.Wait => "Wait", 
			EAction.ModifyEntityDecoration => "ModifyEntityDecoration", 
			EAction.AddBuffToEntity => "AddBuffToEntity", 
			EAction.AddBuffToPlayer => "AddBuffToPlayer", 
			EAction.AddBuffToFollowShooter => "AddBuffToFollowShooter", 
			EAction.LockEntity => "LockEntity", 
			EAction.UnlockEntity => "UnlockEntity", 
			EAction.SetForceLock => "SetForceLock", 
			EAction.SetAreaState => "SetAreaState", 
			EAction.SetWuYinQuState => "SetWuYinQuState", 
			EAction.RemoveBuffFromEntity => "RemoveBuffFromEntity", 
			EAction.RemoveBuffFromPlayer => "RemoveBuffFromPlayer", 
			EAction.SetPlayerMoveControl => "SetPlayerMoveControl", 
			EAction.UnlockTeleportTrigger => "UnlockTeleportTrigger", 
			EAction.ChangeTeamPosition => "ChangeTeamPosition", 
			EAction.ClientChangeTeamPosition => "ClientChangeTeamPosition", 
			EAction.ClaimLevelPlayReward => "ClaimLevelPlayReward", 
			EAction.ClaimDynamicEntityReward => "ClaimDynamicEntityReward", 
			EAction.SetReviveRegion => "SetReviveRegion", 
			EAction.PromptQuestChapterUI => "PromptQuestChapterUI", 
			EAction.FireBullet => "FireBullet", 
			EAction.FireBulletEffect => "FireBulletEffect", 
			EAction.SetAssistCharacterPos => "SetAssistCharacterPos", 
			EAction.SetPlayerPos => "SetPlayerPos", 
			EAction.ClientSetPlayerPos => "ClientSetPlayerPos", 
			EAction.ClientPreEnableSubLevels => "ClientPreEnableSubLevels", 
			EAction.ChangeSelfEntityState => "ChangeSelfEntityState", 
			EAction.InterludeActions => "InterludeActions", 
			EAction.AddBuffToTriggeredEntity => "AddBuffToTriggeredEntity", 
			EAction.RemoveBuffToTriggeredEntity => "RemoveBuffToTriggeredEntity", 
			EAction.DetectTrigger => "DetectTrigger", 
			EAction.ItemFoundationMatch => "ItemFoundationMatch", 
			EAction.SetBattleState => "SetBattleState", 
			EAction.WaitBattleCondition => "WaitBattleCondition", 
			EAction.SendBattleTag => "SendBattleTag", 
			EAction.UnlockSystemItem => "UnlockSystemItem", 
			EAction.ClientUnlockAchievementSystemItem => "ClientUnlockAchievementSystemItem", 
			EAction.RunActions => "RunActions", 
			EAction.CommonTip => "CommonTip", 
			EAction.EndCommonTip => "EndCommonTip", 
			EAction.CommonTip2 => "CommonTip2", 
			EAction.EnableNearbyTracking => "EnableNearbyTracking", 
			EAction.EnableLevelPlay => "EnableLevelPlay", 
			EAction.UnLimitPlayerOperation => "UnLimitPlayerOperation", 
			EAction.LimitPlayerOperation => "LimitPlayerOperation", 
			EAction.SetPlayerOperationRestriction => "SetPlayerOperationRestriction", 
			EAction.ClientSetPlayerOperationRestriction => "ClientSetPlayerOperationRestriction", 
			EAction.LeisureInteract => "LeisureInteract", 
			EAction.NpcLeisureInteract => "NpcLeisureInteract", 
			EAction.ChangePhantom => "ChangePhantom", 
			EAction.RestorePhantom => "RestorePhantom", 
			EAction.TakePlotPhoto => "TakePlotPhoto", 
			EAction.OpenQte => "OpenQte", 
			EAction.Preload => "Preload", 
			EAction.RemovePreloadResource => "RemovePreloadResource", 
			EAction.ExecAlertSystemAction => "ExecAlertSystemAction", 
			EAction.RecordDungeonEvent => "RecordDungeonEvent", 
			EAction.ResetLevelPlay => "ResetLevelPlay", 
			EAction.SetAreaTimeState => "SetAreaTimeState", 
			EAction.GetRewardByInteract => "GetRewardByInteract", 
			EAction.WaitUntilLevelSequenceReachMark => "WaitUntilLevelSequenceReachMark", 
			EAction.EnableKey4Func => "EnableKey4Func", 
			EAction.OpenQuickHackSystem => "OpenQuickHackSystem", 
			EAction.GuestOperateUiAnimation => "GuestOperateUiAnimation", 
			EAction.VehicleEnter => "VehicleEnter", 
			EAction.VehicleEnterNpc => "VehicleEnterNpc", 
			EAction.VehicleExitPlayer => "VehicleExitPlayer", 
			EAction.VehicleExitNpc => "VehicleExitNpc", 
			EAction.VehicleTeleport => "VehicleTeleport", 
			EAction.ClientVehicleTeleport => "ClientVehicleTeleport", 
			EAction.VehiclePlayPassengerVoice => "VehiclePlayPassengerVoice", 
			EAction.VehicleWaterfallClimbing => "VehicleWaterfallClimbing", 
			EAction.TeleportToAndEnterVehicle => "TeleportToAndEnterVehicle", 
			EAction.VehicleMoveWithPathLine => "VehicleMoveWithPathLine", 
			EAction.VehicleSprint => "VehicleSprint", 
			EAction.VehicleSetSpeedImmediately => "VehicleSetSpeedImmediately", 
			EAction.TeleportDungeon => "TeleportDungeon", 
			EAction.SettlementDungeon => "SettlementDungeon", 
			EAction.ClaimDungeonReward => "ClaimDungeonReward", 
			EAction.ExitDungeon => "ExitDungeon", 
			EAction.UnlockDungeonEntry => "UnlockDungeonEntry", 
			EAction.FinishDungeon => "FinishDungeon", 
			EAction.StopUiScreenEffect => "StopUiScreenEffect", 
			EAction.StartFlowTemplate => "StartFlowTemplate", 
			EAction.BeginFlowTemplate => "BeginFlowTemplate", 
			EAction.ChangeFlowTemplate => "ChangeFlowTemplate", 
			EAction.SetFlowTemplate => "SetFlowTemplate", 
			EAction.EndFlowTemplate => "EndFlowTemplate", 
			EAction.CloseFlowTemplate => "CloseFlowTemplate", 
			EAction.SendAiEvent => "SendAiEvent", 
			EAction.FadeInScreen => "FadeInScreen", 
			EAction.FadeOutScreen => "FadeOutScreen", 
			EAction.ChangeFightTeam => "ChangeFightTeam", 
			EAction.ManualOccupations => "ManualOccupations", 
			EAction.AddTrialCharacter => "AddTrialCharacter", 
			EAction.UpdateTrialCharacter => "UpdateTrialCharacter", 
			EAction.RestoreTrialCharacter => "RestoreTrialCharacter", 
			EAction.RemoveTrialCharacter => "RemoveTrialCharacter", 
			EAction.AddGuestCharacter => "AddGuestCharacter", 
			EAction.RemoveGuestCharacter => "RemoveGuestCharacter", 
			EAction.AddTrialFollowShooter => "AddTrialFollowShooter", 
			EAction.RemoveTrialFollowShooter => "RemoveTrialFollowShooter", 
			EAction.EnableFollowShooterAbility => "EnableFollowShooterAbility", 
			EAction.FollowShooterLeisureInteract => "FollowShooterLeisureInteract", 
			EAction.ClientFollowShooterLeisureInteract => "ClientFollowShooterLeisureInteract", 
			EAction.DestroyQuest => "DestroyQuest", 
			EAction.SetCameraAnim => "SetCameraAnim", 
			EAction.RotatorEntity => "RotatorEntity", 
			EAction.TraceSpline => "TraceSpline", 
			EAction.ToggleScanSplineEffect => "ToggleScanSplineEffect", 
			EAction.ChangeTimer => "ChangeTimer", 
			EAction.ToggleTimerPauseState => "ToggleTimerPauseState", 
			EAction.EnableSystem => "EnableSystem", 
			EAction.PostAkEvent => "PostAkEvent", 
			EAction.MoveSceneItem => "MoveSceneItem", 
			EAction.StopSceneItemMove => "StopSceneItemMove", 
			EAction.ChangeLiftTarget => "ChangeLiftTarget", 
			EAction.HideByRangeInFlow => "HideByRangeInFlow", 
			EAction.ShowAllHidedGroupInFlow => "ShowAllHidedGroupInFlow", 
			EAction.OpenSimpleGameplay => "OpenSimpleGameplay", 
			EAction.ToggleRideFlyingCarUiGameplay => "ToggleRideFlyingCarUiGameplay", 
			EAction.ChangeActorTalker => "ChangeActorTalker", 
			EAction.SwitchSubLevels => "SwitchSubLevels", 
			EAction.SwitchDataLayers => "SwitchDataLayers", 
			EAction.ActivateResetPoint => "ActivateResetPoint", 
			EAction.TeleportToLatestResetPoint => "TeleportToLatestResetPoint", 
			EAction.SetWeather => "SetWeather", 
			EAction.SetTimeLockState => "SetTimeLockState", 
			EAction.SetWeatherLockState => "SetWeatherLockState", 
			EAction.AdjustPlayerCamera => "AdjustPlayerCamera", 
			EAction.AdjustPlayerCameraGravity => "AdjustPlayerCameraGravity", 
			EAction.RestorePlayerCameraAdjustment => "RestorePlayerCameraAdjustment", 
			EAction.EnterMovieCamera => "EnterMovieCamera", 
			EAction.ExitMovieCamera => "ExitMovieCamera", 
			EAction.ResetPlayerCameraFocus => "ResetPlayerCameraFocus", 
			EAction.UsePhantomSkill => "UsePhantomSkill", 
			EAction.ChangePhantomFormation => "ChangePhantomFormation", 
			EAction.RestorePhantomFormation => "RestorePhantomFormation", 
			EAction.EnterOrbitalCamera => "EnterOrbitalCamera", 
			EAction.ExitOrbitalCamera => "ExitOrbitalCamera", 
			EAction.EnableSplineMoveModel => "EnableSplineMoveModel", 
			EAction.SetSportsState => "SetSportsState", 
			EAction.PlayLevelSequence => "PlayLevelSequence", 
			EAction.EnableTakePhotoClip => "EnableTakePhotoClip", 
			EAction.SetExploreState => "SetExploreState", 
			EAction.EnableAoiNotify => "EnableAoiNotify", 
			EAction.ChangeEntityPrefabPerformance => "ChangeEntityPrefabPerformance", 
			EAction.ModifySceneItemAttributeTag => "ModifySceneItemAttributeTag", 
			EAction.ClientModifyTargetTag => "ClientModifyTargetTag", 
			EAction.ToggleMapMarkState => "ToggleMapMarkState", 
			EAction.FocusOnMapMark => "FocusOnMapMark", 
			EAction.ToggleHighlightExploreUi => "ToggleHighlightExploreUi", 
			EAction.EnableTemporaryTeleport => "EnableTemporaryTeleport", 
			EAction.SetTeleControl => "SetTeleControl", 
			EAction.ActiveAntiGravitySafePoint => "ActiveAntiGravitySafePoint", 
			EAction.TriggerSpecificScanEffect => "TriggerSpecificScanEffect", 
			EAction.SendClientEvent => "SendClientEvent", 
			EAction.ClearFishingCabinInSaleItems => "ClearFishingCabinInSaleItems", 
			EAction.AcceptFishingEntrust => "AcceptFishingEntrust", 
			EAction.DestroyFishingBoat => "DestroyFishingBoat", 
			EAction.SlideRailStart => "SlideRailStart", 
			EAction.SlideRailEnd => "SlideRailEnd", 
			EAction.SlidePerformStart => "SlidePerformStart", 
			EAction.BvbSendSystemEvent => "BvbSendSystemEvent", 
			EAction.BvbSendAiEvent => "BvbSendAiEvent", 
			EAction.BvbPlayDialog => "BvbPlayDialog", 
			EAction.BvbPlayerOperationConstraint => "BvbPlayerOperationConstraint", 
			EAction.BvbSkipChallenge => "BvbSkipChallenge", 
			EAction.SetSpineAnimation => "SetSpineAnimation", 
			EAction.ChangeEntityCamp => "ChangeEntityCamp", 
			EAction.TrapDefenseChangeMiniMap => "TrapDefenseChangeMiniMap", 
			EAction.TrapDefensePlayerOperationConstraint => "TrapDefensePlayerOperationConstraint", 
			EAction.RogueGotoNextFloor => "RogueGotoNextFloor", 
			EAction.RogueSelectRoom => "RogueSelectRoom", 
			EAction.RogueActivatePortal => "RogueActivatePortal", 
			EAction.RogueReceiveReward => "RogueReceiveReward", 
			EAction.ExecRiskHarvestEffect => "ExecRiskHarvestEffect", 
			EAction.MowingTowerGotoNextFloor => "MowingTowerGotoNextFloor", 
			EAction.SlashAndTowerGotoNextFloor => "SlashAndTowerGotoNextFloor", 
			EAction.RoleTowerGotoNextFloor => "RoleTowerGotoNextFloor", 
			EAction.DangoAbyssActivatePortal => "DangoAbyssActivatePortal", 
			EAction.DangoAbyssGotoNextFloor => "DangoAbyssGotoNextFloor", 
			EAction.DangoAbyssCreateRewardTreasureBox => "DangoAbyssCreateRewardTreasureBox", 
			EAction.DangoAbyssReceiveReward => "DangoAbyssReceiveReward", 
			EAction.RoverRogueRoomFinish => "RoverRogueRoomFinish", 
			EAction.RoverRogueActivate => "RoverRogueActivate", 
			EAction.RoverRogueCreateRoomReward => "RoverRogueCreateRoomReward", 
			EAction.EnableActor => "EnableActor", 
			EAction.ModifyActorMaterial => "ModifyActorMaterial", 
			EAction.SpecialOpModifyActorMaterialParamBySplineProgress => "SpecialOpModifyActorMaterialParamBySplineProgress", 
			EAction.ModifyActorMedia => "ModifyActorMedia", 
			EAction.ToggleAirWall => "ToggleAirWall", 
			EAction.SetDataLayerTransitions => "SetDataLayerTransitions", 
			EAction.TriggerCameraShake => "TriggerCameraShake", 
			EAction.TriggerGamepadShake => "TriggerGamepadShake", 
			EAction.CreatePrefab => "CreatePrefab", 
			EAction.DestroyPrefab => "DestroyPrefab", 
			EAction.ExecBattleAction => "ExecBattleAction", 
			EAction.ExecClientBattleAction => "ExecClientBattleAction", 
			EAction.RecoverDurability => "RecoverDurability", 
			EAction.SetRegionConfig => "SetRegionConfig", 
			EAction.SetJigsawItem => "SetJigsawItem", 
			EAction.SetJigsawFoundation => "SetJigsawFoundation", 
			EAction.ResetEntity => "ResetEntity", 
			EAction.PlayDynamicSettlement => "PlayDynamicSettlement", 
			EAction.SetInteractionLockState => "SetInteractionLockState", 
			EAction.FinishCondition => "FinishCondition", 
			EAction.ClearEntityVisibleTag => "ClearEntityVisibleTag", 
			EAction.SetEntityPos => "SetEntityPos", 
			EAction.ResetEntityPos => "ResetEntityPos", 
			EAction.ServerSetPlayerPos => "ServerSetPlayerPos", 
			EAction.FixTeleControllerPos => "FixTeleControllerPos", 
			EAction.CustomJson => "CustomJson", 
			EAction.FixFoundationRelation => "FixFoundationRelation", 
			EAction.FixShowTargetRange => "FixShowTargetRange", 
			EAction.TraceCurrentQuest => "TraceCurrentQuest", 
			EAction.ForceOccupations => "ForceOccupations", 
			EAction.ServerForceEnableLevelPlay => "ServerForceEnableLevelPlay", 
			EAction.TeleportDungeonPos => "TeleportDungeonPos", 
			EAction.SetTimeScale => "SetTimeScale", 
			EAction.FixGetItem => "FixGetItem", 
			EAction.SetAudioState => "SetAudioState", 
			EAction.PerformerAiSplineMove => "PerformerAiSplineMove", 
			EAction.PerformerAiMoveTo => "PerformerAiMoveTo", 
			EAction.EnterPatrolState => "EnterPatrolState", 
			EAction.PerformAiHideSelf => "PerformAiHideSelf", 
			EAction.ExecResurrection => "ExecResurrection", 
			EAction.HideSpecificEntities => "HideSpecificEntities", 
			EAction.ShowSpecificEntities => "ShowSpecificEntities", 
			EAction.HideTargetRange => "HideTargetRange", 
			EAction.ShowTargetRange => "ShowTargetRange", 
			EAction.HideGroup => "HideGroup", 
			EAction.ShowHidedGroup => "ShowHidedGroup", 
			EAction.ReignsSetPropertyVisible => "ReignsSetPropertyVisible", 
			EAction.ReignsChangeBackground => "ReignsChangeBackground", 
			EAction.ReignsChangePlayerName => "ReignsChangePlayerName", 
			EAction.ReignsCallCard => "ReignsCallCard", 
			EAction.ReignsTriggerGuide => "ReignsTriggerGuide", 
			EAction.ReignsAddBuff => "ReignsAddBuff", 
			EAction.ReignsCheckSettle => "ReignsCheckSettle", 
			EAction.HonamiStoryInteractPickUp => "HonamiStoryInteractPickUp", 
			EAction.HonamiStoryReceiveCorruptedChestReward => "HonamiStoryReceiveCorruptedChestReward", 
			EAction.HonamiStoryActivateSafeEvacuation => "HonamiStoryActivateSafeEvacuation", 
			EAction.HonamiStoryGetItem => "HonamiStoryGetItem", 
			EAction.HonamiStorySetFormation => "HonamiStorySetFormation", 
			EAction.InfrActivityUpgradeInfrastructure => "InfrActivityUpgradeInfrastructure", 
			EAction.SetNpcGroupPerform => "SetNpcGroupPerform", 
			EAction.RemoveNpcGroupPerform => "RemoveNpcGroupPerform", 
			EAction.EnableEntityLookAt => "EnableEntityLookAt", 
			EAction.DisableEntityLookAt => "DisableEntityLookAt", 
			EAction.OverrideAiBehaviorTree => "OverrideAiBehaviorTree", 
			EAction.RestoreAiBehaviorTree => "RestoreAiBehaviorTree", 
			EAction.FlowDefineNpcGroupPerform => "FlowDefineNpcGroupPerform", 
			EAction.SeqEventAddTagToSelf => "SeqEventAddTagToSelf", 
			EAction.SeqEventFireBullet => "SeqEventFireBullet", 
			EAction.SetMotorSpeed => "SetMotorSpeed", 
			EAction.StartMotorCruise => "StartMotorCruise", 
			EAction.StopMotorCruise => "StopMotorCruise", 
			EAction.DriveMotorInSpecConfig => "DriveMotorInSpecConfig", 
			EAction.MotorSoarInWindField => "MotorSoarInWindField", 
			EAction.CollectSunSpirit => "CollectSunSpirit", 
			EAction.PerformSunSpiritGearRoundTrip => "PerformSunSpiritGearRoundTrip", 
			EAction.TriggerDeadeyeMode => "TriggerDeadeyeMode", 
			EAction.OpenSystemBoardWithReturn => "OpenSystemBoardWithReturn", 
			EAction.ResumeSystemRewardPopup => "ResumeSystemRewardPopup", 
			EAction.SummonEntity => "SummonEntity", 
			EAction.DestroySummonedEntities => "DestroySummonedEntities", 
			EAction.SetupMoraleSystem => "SetupMoraleSystem", 
			EAction.GiantToggleModel => "GiantToggleModel", 
			EAction.GiantTriggerResponse => "GiantTriggerResponse", 
			EAction.ActivateGiantTotalProgressNode => "ActivateGiantTotalProgressNode", 
			EAction.RunActorCustomEvent => "RunActorCustomEvent", 
			EAction.RequestSystemFunction => "RequestSystemFunction", 
			EAction.PlayWalkingOverlayMontage => "PlayWalkingOverlayMontage", 
			EAction.ChangeNpcAbpState => "ChangeNpcAbpState", 
			EAction.CloseWalkingOverlayMontage => "CloseWalkingOverlayMontage", 
			EAction.SetSkillButtonEffect => "SetSkillButtonEffect", 
			EAction.ScanEnrichmentArea => "ScanEnrichmentArea", 
			EAction.TriggerSystemRandomPlot => "TriggerSystemRandomPlot", 
			EAction.SetAudioEnable => "SetAudioEnable", 
			EAction.PhoneSystemInteract => "PhoneSystemInteract", 
			EAction.RollBlockGetReward => "RollBlockGetReward", 
			EAction.EnterMovieMode => "EnterMovieMode", 
			EAction.ExitMovieMode => "ExitMovieMode", 
			EAction.StartRoadNetworkNavigation => "StartRoadNetworkNavigation", 
			EAction.SetWayOccupancyState => "SetWayOccupancyState", 
			EAction.SendSceneActorsEvent => "SendSceneActorsEvent", 
			EAction.ExecBpActorFunc => "ExecBpActorFunc", 
			EAction.ResetPlayerPosWithPresentation => "ResetPlayerPosWithPresentation", 
			EAction.PlayerLookTowards => "PlayerLookTowards", 
			EAction.DrinksRollRoleRequirement => "DrinksRollRoleRequirement", 
			EAction.SetBlendAnim => "SetBlendAnim", 
			EAction.ReportTrackingEvent => "ReportTrackingEvent", 
			EAction.TetrisThrowBlock => "TetrisThrowBlock", 
			EAction.TetrisGameComplete => "TetrisGameComplete", 
			EAction.TetrisTriggerDelayFall => "TetrisTriggerDelayFall", 
			EAction.BossPilingRandomBuff => "BossPilingRandomBuff", 
			EAction.BossPilingEnterNextInst => "BossPilingEnterNextInst", 
			EAction.DollGrabItemDelivery => "DollGrabItemDelivery", 
			EAction.AvgPlayRoleAction => "AvgPlayRoleAction", 
			EAction.AvgMoveRole => "AvgMoveRole", 
			EAction.AvgFocusRole => "AvgFocusRole", 
			EAction.AvgShakeUi => "AvgShakeUi", 
			EAction.DestroyDynamicEntities => "DestroyDynamicEntities", 
			EAction.SheriffUnlockClue => "SheriffUnlockClue", 
			EAction.SheriffUnlockProgress => "SheriffUnlockProgress", 
			EAction.SheriffChangeCriminalState => "SheriffChangeCriminalState", 
			EAction.SheriffChangeCriminalIdentity => "SheriffChangeCriminalIdentity", 
			EAction.SheriffUnlockEnding => "SheriffUnlockEnding", 
			EAction.SetSubScreenMode => "SetSubScreenMode", 
			EAction.ClientSetSeasonState => "ClientSetSeasonState", 
			EAction.SeasonWeatherSetRotationLock => "SeasonWeatherSetRotationLock", 
			EAction.SeasonWeatherChangeTo => "SeasonWeatherChangeTo", 
			EAction.SeasonWeatherUnlockSpecial => "SeasonWeatherUnlockSpecial", 
			EAction.ToggleDragActorPlay => "ToggleDragActorPlay", 
			EAction.SetTargetElementalAbility => "SetTargetElementalAbility", 
			EAction.ToggleEntityElementalAbility => "ToggleEntityElementalAbility", 
			EAction.CaptureElementalBox => "CaptureElementalBox", 
			EAction.ChangeElementalBoxState => "ChangeElementalBoxState", 
			EAction.SetElementalBoxToTarget => "SetElementalBoxToTarget", 
			EAction.DarkTideExecutePoisonCircle => "DarkTideExecutePoisonCircle", 
			EAction.DarkTideSetMapMarkState => "DarkTideSetMapMarkState", 
			EAction.DarkTideSwitchStage => "DarkTideSwitchStage", 
			EAction.DarkTideInteractPickUp => "DarkTideInteractPickUp", 
			EAction.DarkTideRecoverHpPotion => "DarkTideRecoverHpPotion", 
			EAction.DarkTideRaiseHpPotionLimit => "DarkTideRaiseHpPotionLimit", 
			EAction.DarkTideRefreshBuff => "DarkTideRefreshBuff", 
			EAction.DarkTideApplyRewardEffect => "DarkTideApplyRewardEffect", 
			EAction.DarkTideReceiveChestReward => "DarkTideReceiveChestReward", 
			EAction.DarkTideCreateDropBox => "DarkTideCreateDropBox", 
			EAction.OverrideAbpAnimScheme => "OverrideAbpAnimScheme", 
			EAction.HandBookModifySystemProgress => "HandBookModifySystemProgress", 
			EAction.ClientExecEntityPrefabAction => "ClientExecEntityPrefabAction", 
			EAction.LiveSetUi => "LiveSetUi", 
			EAction.LiveSetDanmaku => "LiveSetDanmaku", 
			EAction.LiveSetParam => "LiveSetParam", 
			EAction.LiveSetSc => "LiveSetSc", 
			_ => value.ToString(), 
		};
	}

	public static EAction FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAction 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAction value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAction.Undefined;
			return false;
		}
		switch (name)
		{
		case "Undefined":
			value = EAction.Undefined;
			return true;
		case "Activate":
			value = EAction.Activate;
			return true;
		case "AccpetCurrentQuest":
			value = EAction.AccpetCurrentQuest;
			return true;
		case "AddFlowInteractOption":
			value = EAction.AddFlowInteractOption;
			return true;
		case "SetTime":
			value = EAction.SetTime;
			return true;
		case "AwakeEntity":
			value = EAction.AwakeEntity;
			return true;
		case "CalculateVar":
			value = EAction.CalculateVar;
			return true;
		case "RandomVar":
			value = EAction.RandomVar;
			return true;
		case "CallByCondition":
			value = EAction.CallByCondition;
			return true;
		case "CallFunction":
			value = EAction.CallFunction;
			return true;
		case "CameraLookAt":
			value = EAction.CameraLookAt;
			return true;
		case "StopCameraLookAt":
			value = EAction.StopCameraLookAt;
			return true;
		case "EnableHostility":
			value = EAction.EnableHostility;
			return true;
		case "ChangeActorState":
			value = EAction.ChangeActorState;
			return true;
		case "ChangeBehaviorState":
			value = EAction.ChangeBehaviorState;
			return true;
		case "ChangeEntityState":
			value = EAction.ChangeEntityState;
			return true;
		case "ChangeNpcPerformState":
			value = EAction.ChangeNpcPerformState;
			return true;
		case "ChangeInteractOptionText":
			value = EAction.ChangeInteractOptionText;
			return true;
		case "ChangeOtherState":
			value = EAction.ChangeOtherState;
			return true;
		case "ChangeRandomState":
			value = EAction.ChangeRandomState;
			return true;
		case "ChangeState":
			value = EAction.ChangeState;
			return true;
		case "Collect":
			value = EAction.Collect;
			return true;
		case "CompleteChildQuest":
			value = EAction.CompleteChildQuest;
			return true;
		case "Destroy":
			value = EAction.Destroy;
			return true;
		case "DestroyAllChild":
			value = EAction.DestroyAllChild;
			return true;
		case "DestroyEntity":
			value = EAction.DestroyEntity;
			return true;
		case "DestroySelf":
			value = EAction.DestroySelf;
			return true;
		case "DoCalculate":
			value = EAction.DoCalculate;
			return true;
		case "EnableFunction":
			value = EAction.EnableFunction;
			return true;
		case "EnableClientFunction":
			value = EAction.EnableClientFunction;
			return true;
		case "FaceToPos":
			value = EAction.FaceToPos;
			return true;
		case "FinishDoInteract":
			value = EAction.FinishDoInteract;
			return true;
		case "FinishState":
			value = EAction.FinishState;
			return true;
		case "FinishTalk":
			value = EAction.FinishTalk;
			return true;
		case "GetItem":
			value = EAction.GetItem;
			return true;
		case "DestroyQuestItem":
			value = EAction.DestroyQuestItem;
			return true;
		case "GuideTrigger":
			value = EAction.GuideTrigger;
			return true;
		case "CompleteGuide":
			value = EAction.CompleteGuide;
			return true;
		case "Invoke":
			value = EAction.Invoke;
			return true;
		case "JumpTalk":
			value = EAction.JumpTalk;
			return true;
		case "Log":
			value = EAction.Log;
			return true;
		case "MoveToPos":
			value = EAction.MoveToPos;
			return true;
		case "MoveWithSpline":
			value = EAction.MoveWithSpline;
			return true;
		case "NewMoveWithSpline":
			value = EAction.NewMoveWithSpline;
			return true;
		case "StopNewMoveWithSpline":
			value = EAction.StopNewMoveWithSpline;
			return true;
		case "CharacterMoveToPoint":
			value = EAction.CharacterMoveToPoint;
			return true;
		case "PlayerMoveToPoint":
			value = EAction.PlayerMoveToPoint;
			return true;
		case "NpcMoveToPoint":
			value = EAction.NpcMoveToPoint;
			return true;
		case "AssistCharacterMoveToPoint":
			value = EAction.AssistCharacterMoveToPoint;
			return true;
		case "OpenSystemBoard":
			value = EAction.OpenSystemBoard;
			return true;
		case "OpenSystemFunction":
			value = EAction.OpenSystemFunction;
			return true;
		case "PlayCustomSequence":
			value = EAction.PlayCustomSequence;
			return true;
		case "PlayerLookAt":
			value = EAction.PlayerLookAt;
			return true;
		case "EntityLookAt":
			value = EAction.EntityLookAt;
			return true;
		case "EntityTurnTo":
			value = EAction.EntityTurnTo;
			return true;
		case "CharacterLookAt":
			value = EAction.CharacterLookAt;
			return true;
		case "PlayFlow":
			value = EAction.PlayFlow;
			return true;
		case "PlayMovie":
			value = EAction.PlayMovie;
			return true;
		case "PlayEffect":
			value = EAction.PlayEffect;
			return true;
		case "PlayEffect2":
			value = EAction.PlayEffect2;
			return true;
		case "RemoveEffect":
			value = EAction.RemoveEffect;
			return true;
		case "PlayMontage":
			value = EAction.PlayMontage;
			return true;
		case "PlayRegisteredMontage":
			value = EAction.PlayRegisteredMontage;
			return true;
		case "PlaySequenceData":
			value = EAction.PlaySequenceData;
			return true;
		case "PlayerInput":
			value = EAction.PlayerInput;
			return true;
		case "Prompt":
			value = EAction.Prompt;
			return true;
		case "AddPlayBubble":
			value = EAction.AddPlayBubble;
			return true;
		case "PlayBubble":
			value = EAction.PlayBubble;
			return true;
		case "ClearPlayBubble":
			value = EAction.ClearPlayBubble;
			return true;
		case "EnableAI":
			value = EAction.EnableAI;
			return true;
		case "RemoveFlowInteractOption":
			value = EAction.RemoveFlowInteractOption;
			return true;
		case "SendNpcMail":
			value = EAction.SendNpcMail;
			return true;
		case "SetBehaviorIsPaused":
			value = EAction.SetBehaviorIsPaused;
			return true;
		case "SetCameraMode":
			value = EAction.SetCameraMode;
			return true;
		case "SetEntityVisible":
			value = EAction.SetEntityVisible;
			return true;
		case "SetEntityClientVisible":
			value = EAction.SetEntityClientVisible;
			return true;
		case "SetEntityClientVisibleSave":
			value = EAction.SetEntityClientVisibleSave;
			return true;
		case "SetHeadIconVisible":
			value = EAction.SetHeadIconVisible;
			return true;
		case "SetMoveSpeed":
			value = EAction.SetMoveSpeed;
			return true;
		case "SetNumberVar":
			value = EAction.SetNumberVar;
			return true;
		case "SetPlotMode":
			value = EAction.SetPlotMode;
			return true;
		case "SetPos":
			value = EAction.SetPos;
			return true;
		case "SetVar":
			value = EAction.SetVar;
			return true;
		case "SetActorVar":
			value = EAction.SetActorVar;
			return true;
		case "ShowCenterText":
			value = EAction.ShowCenterText;
			return true;
		case "ShowMessage":
			value = EAction.ShowMessage;
			return true;
		case "ShowTalk":
			value = EAction.ShowTalk;
			return true;
		case "ModifySceneUiSubtitle":
			value = EAction.ModifySceneUiSubtitle;
			return true;
		case "SimpleMove":
			value = EAction.SimpleMove;
			return true;
		case "SpawnChild":
			value = EAction.SpawnChild;
			return true;
		case "SpawnEntity":
			value = EAction.SpawnEntity;
			return true;
		case "SyncVarToActorState":
			value = EAction.SyncVarToActorState;
			return true;
		case "Wait":
			value = EAction.Wait;
			return true;
		case "ModifyEntityDecoration":
			value = EAction.ModifyEntityDecoration;
			return true;
		case "AddBuffToEntity":
			value = EAction.AddBuffToEntity;
			return true;
		case "AddBuffToPlayer":
			value = EAction.AddBuffToPlayer;
			return true;
		case "AddBuffToFollowShooter":
			value = EAction.AddBuffToFollowShooter;
			return true;
		case "LockEntity":
			value = EAction.LockEntity;
			return true;
		case "UnlockEntity":
			value = EAction.UnlockEntity;
			return true;
		case "SetForceLock":
			value = EAction.SetForceLock;
			return true;
		case "SetAreaState":
			value = EAction.SetAreaState;
			return true;
		case "SetWuYinQuState":
			value = EAction.SetWuYinQuState;
			return true;
		case "RemoveBuffFromEntity":
			value = EAction.RemoveBuffFromEntity;
			return true;
		case "RemoveBuffFromPlayer":
			value = EAction.RemoveBuffFromPlayer;
			return true;
		case "SetPlayerMoveControl":
			value = EAction.SetPlayerMoveControl;
			return true;
		case "UnlockTeleportTrigger":
			value = EAction.UnlockTeleportTrigger;
			return true;
		case "ChangeTeamPosition":
			value = EAction.ChangeTeamPosition;
			return true;
		case "ClientChangeTeamPosition":
			value = EAction.ClientChangeTeamPosition;
			return true;
		case "ClaimLevelPlayReward":
			value = EAction.ClaimLevelPlayReward;
			return true;
		case "ClaimDynamicEntityReward":
			value = EAction.ClaimDynamicEntityReward;
			return true;
		case "SetReviveRegion":
			value = EAction.SetReviveRegion;
			return true;
		case "PromptQuestChapterUI":
			value = EAction.PromptQuestChapterUI;
			return true;
		case "FireBullet":
			value = EAction.FireBullet;
			return true;
		case "FireBulletEffect":
			value = EAction.FireBulletEffect;
			return true;
		case "SetAssistCharacterPos":
			value = EAction.SetAssistCharacterPos;
			return true;
		case "SetPlayerPos":
			value = EAction.SetPlayerPos;
			return true;
		case "ClientSetPlayerPos":
			value = EAction.ClientSetPlayerPos;
			return true;
		case "ClientPreEnableSubLevels":
			value = EAction.ClientPreEnableSubLevels;
			return true;
		case "ChangeSelfEntityState":
			value = EAction.ChangeSelfEntityState;
			return true;
		case "InterludeActions":
			value = EAction.InterludeActions;
			return true;
		case "AddBuffToTriggeredEntity":
			value = EAction.AddBuffToTriggeredEntity;
			return true;
		case "RemoveBuffToTriggeredEntity":
			value = EAction.RemoveBuffToTriggeredEntity;
			return true;
		case "DetectTrigger":
			value = EAction.DetectTrigger;
			return true;
		case "ItemFoundationMatch":
			value = EAction.ItemFoundationMatch;
			return true;
		case "SetBattleState":
			value = EAction.SetBattleState;
			return true;
		case "WaitBattleCondition":
			value = EAction.WaitBattleCondition;
			return true;
		case "SendBattleTag":
			value = EAction.SendBattleTag;
			return true;
		case "UnlockSystemItem":
			value = EAction.UnlockSystemItem;
			return true;
		case "ClientUnlockAchievementSystemItem":
			value = EAction.ClientUnlockAchievementSystemItem;
			return true;
		case "RunActions":
			value = EAction.RunActions;
			return true;
		case "CommonTip":
			value = EAction.CommonTip;
			return true;
		case "EndCommonTip":
			value = EAction.EndCommonTip;
			return true;
		case "CommonTip2":
			value = EAction.CommonTip2;
			return true;
		case "EnableNearbyTracking":
			value = EAction.EnableNearbyTracking;
			return true;
		case "EnableLevelPlay":
			value = EAction.EnableLevelPlay;
			return true;
		case "UnLimitPlayerOperation":
			value = EAction.UnLimitPlayerOperation;
			return true;
		case "LimitPlayerOperation":
			value = EAction.LimitPlayerOperation;
			return true;
		case "SetPlayerOperationRestriction":
			value = EAction.SetPlayerOperationRestriction;
			return true;
		case "ClientSetPlayerOperationRestriction":
			value = EAction.ClientSetPlayerOperationRestriction;
			return true;
		case "LeisureInteract":
			value = EAction.LeisureInteract;
			return true;
		case "NpcLeisureInteract":
			value = EAction.NpcLeisureInteract;
			return true;
		case "ChangePhantom":
			value = EAction.ChangePhantom;
			return true;
		case "RestorePhantom":
			value = EAction.RestorePhantom;
			return true;
		case "TakePlotPhoto":
			value = EAction.TakePlotPhoto;
			return true;
		case "OpenQte":
			value = EAction.OpenQte;
			return true;
		case "Preload":
			value = EAction.Preload;
			return true;
		case "RemovePreloadResource":
			value = EAction.RemovePreloadResource;
			return true;
		case "ExecAlertSystemAction":
			value = EAction.ExecAlertSystemAction;
			return true;
		case "RecordDungeonEvent":
			value = EAction.RecordDungeonEvent;
			return true;
		case "ResetLevelPlay":
			value = EAction.ResetLevelPlay;
			return true;
		case "SetAreaTimeState":
			value = EAction.SetAreaTimeState;
			return true;
		case "GetRewardByInteract":
			value = EAction.GetRewardByInteract;
			return true;
		case "WaitUntilLevelSequenceReachMark":
			value = EAction.WaitUntilLevelSequenceReachMark;
			return true;
		case "EnableKey4Func":
			value = EAction.EnableKey4Func;
			return true;
		case "OpenQuickHackSystem":
			value = EAction.OpenQuickHackSystem;
			return true;
		case "GuestOperateUiAnimation":
			value = EAction.GuestOperateUiAnimation;
			return true;
		case "VehicleEnter":
			value = EAction.VehicleEnter;
			return true;
		case "VehicleEnterNpc":
			value = EAction.VehicleEnterNpc;
			return true;
		case "VehicleExitPlayer":
			value = EAction.VehicleExitPlayer;
			return true;
		case "VehicleExitNpc":
			value = EAction.VehicleExitNpc;
			return true;
		case "VehicleTeleport":
			value = EAction.VehicleTeleport;
			return true;
		case "ClientVehicleTeleport":
			value = EAction.ClientVehicleTeleport;
			return true;
		case "VehiclePlayPassengerVoice":
			value = EAction.VehiclePlayPassengerVoice;
			return true;
		case "VehicleWaterfallClimbing":
			value = EAction.VehicleWaterfallClimbing;
			return true;
		case "TeleportToAndEnterVehicle":
			value = EAction.TeleportToAndEnterVehicle;
			return true;
		case "VehicleMoveWithPathLine":
			value = EAction.VehicleMoveWithPathLine;
			return true;
		case "VehicleSprint":
			value = EAction.VehicleSprint;
			return true;
		case "VehicleSetSpeedImmediately":
			value = EAction.VehicleSetSpeedImmediately;
			return true;
		case "TeleportDungeon":
			value = EAction.TeleportDungeon;
			return true;
		case "SettlementDungeon":
			value = EAction.SettlementDungeon;
			return true;
		case "ClaimDungeonReward":
			value = EAction.ClaimDungeonReward;
			return true;
		case "ExitDungeon":
			value = EAction.ExitDungeon;
			return true;
		case "UnlockDungeonEntry":
			value = EAction.UnlockDungeonEntry;
			return true;
		case "FinishDungeon":
			value = EAction.FinishDungeon;
			return true;
		case "StopUiScreenEffect":
			value = EAction.StopUiScreenEffect;
			return true;
		case "StartFlowTemplate":
			value = EAction.StartFlowTemplate;
			return true;
		case "BeginFlowTemplate":
			value = EAction.BeginFlowTemplate;
			return true;
		case "ChangeFlowTemplate":
			value = EAction.ChangeFlowTemplate;
			return true;
		case "SetFlowTemplate":
			value = EAction.SetFlowTemplate;
			return true;
		case "EndFlowTemplate":
			value = EAction.EndFlowTemplate;
			return true;
		case "CloseFlowTemplate":
			value = EAction.CloseFlowTemplate;
			return true;
		case "SendAiEvent":
			value = EAction.SendAiEvent;
			return true;
		case "FadeInScreen":
			value = EAction.FadeInScreen;
			return true;
		case "FadeOutScreen":
			value = EAction.FadeOutScreen;
			return true;
		case "ChangeFightTeam":
			value = EAction.ChangeFightTeam;
			return true;
		case "ManualOccupations":
			value = EAction.ManualOccupations;
			return true;
		case "AddTrialCharacter":
			value = EAction.AddTrialCharacter;
			return true;
		case "UpdateTrialCharacter":
			value = EAction.UpdateTrialCharacter;
			return true;
		case "RestoreTrialCharacter":
			value = EAction.RestoreTrialCharacter;
			return true;
		case "RemoveTrialCharacter":
			value = EAction.RemoveTrialCharacter;
			return true;
		case "AddGuestCharacter":
			value = EAction.AddGuestCharacter;
			return true;
		case "RemoveGuestCharacter":
			value = EAction.RemoveGuestCharacter;
			return true;
		case "AddTrialFollowShooter":
			value = EAction.AddTrialFollowShooter;
			return true;
		case "RemoveTrialFollowShooter":
			value = EAction.RemoveTrialFollowShooter;
			return true;
		case "EnableFollowShooterAbility":
			value = EAction.EnableFollowShooterAbility;
			return true;
		case "FollowShooterLeisureInteract":
			value = EAction.FollowShooterLeisureInteract;
			return true;
		case "ClientFollowShooterLeisureInteract":
			value = EAction.ClientFollowShooterLeisureInteract;
			return true;
		case "DestroyQuest":
			value = EAction.DestroyQuest;
			return true;
		case "SetCameraAnim":
			value = EAction.SetCameraAnim;
			return true;
		case "RotatorEntity":
			value = EAction.RotatorEntity;
			return true;
		case "TraceSpline":
			value = EAction.TraceSpline;
			return true;
		case "ToggleScanSplineEffect":
			value = EAction.ToggleScanSplineEffect;
			return true;
		case "ChangeTimer":
			value = EAction.ChangeTimer;
			return true;
		case "ToggleTimerPauseState":
			value = EAction.ToggleTimerPauseState;
			return true;
		case "EnableSystem":
			value = EAction.EnableSystem;
			return true;
		case "PostAkEvent":
			value = EAction.PostAkEvent;
			return true;
		case "MoveSceneItem":
			value = EAction.MoveSceneItem;
			return true;
		case "StopSceneItemMove":
			value = EAction.StopSceneItemMove;
			return true;
		case "ChangeLiftTarget":
			value = EAction.ChangeLiftTarget;
			return true;
		case "HideByRangeInFlow":
			value = EAction.HideByRangeInFlow;
			return true;
		case "ShowAllHidedGroupInFlow":
			value = EAction.ShowAllHidedGroupInFlow;
			return true;
		case "OpenSimpleGameplay":
			value = EAction.OpenSimpleGameplay;
			return true;
		case "ToggleRideFlyingCarUiGameplay":
			value = EAction.ToggleRideFlyingCarUiGameplay;
			return true;
		case "ChangeActorTalker":
			value = EAction.ChangeActorTalker;
			return true;
		case "SwitchSubLevels":
			value = EAction.SwitchSubLevels;
			return true;
		case "SwitchDataLayers":
			value = EAction.SwitchDataLayers;
			return true;
		case "ActivateResetPoint":
			value = EAction.ActivateResetPoint;
			return true;
		case "TeleportToLatestResetPoint":
			value = EAction.TeleportToLatestResetPoint;
			return true;
		case "SetWeather":
			value = EAction.SetWeather;
			return true;
		case "SetTimeLockState":
			value = EAction.SetTimeLockState;
			return true;
		case "SetWeatherLockState":
			value = EAction.SetWeatherLockState;
			return true;
		case "AdjustPlayerCamera":
			value = EAction.AdjustPlayerCamera;
			return true;
		case "AdjustPlayerCameraGravity":
			value = EAction.AdjustPlayerCameraGravity;
			return true;
		case "RestorePlayerCameraAdjustment":
			value = EAction.RestorePlayerCameraAdjustment;
			return true;
		case "EnterMovieCamera":
			value = EAction.EnterMovieCamera;
			return true;
		case "ExitMovieCamera":
			value = EAction.ExitMovieCamera;
			return true;
		case "ResetPlayerCameraFocus":
			value = EAction.ResetPlayerCameraFocus;
			return true;
		case "UsePhantomSkill":
			value = EAction.UsePhantomSkill;
			return true;
		case "ChangePhantomFormation":
			value = EAction.ChangePhantomFormation;
			return true;
		case "RestorePhantomFormation":
			value = EAction.RestorePhantomFormation;
			return true;
		case "EnterOrbitalCamera":
			value = EAction.EnterOrbitalCamera;
			return true;
		case "ExitOrbitalCamera":
			value = EAction.ExitOrbitalCamera;
			return true;
		case "EnableSplineMoveModel":
			value = EAction.EnableSplineMoveModel;
			return true;
		case "SetSportsState":
			value = EAction.SetSportsState;
			return true;
		case "PlayLevelSequence":
			value = EAction.PlayLevelSequence;
			return true;
		case "EnableTakePhotoClip":
			value = EAction.EnableTakePhotoClip;
			return true;
		case "SetExploreState":
			value = EAction.SetExploreState;
			return true;
		case "EnableAoiNotify":
			value = EAction.EnableAoiNotify;
			return true;
		case "ChangeEntityPrefabPerformance":
			value = EAction.ChangeEntityPrefabPerformance;
			return true;
		case "ModifySceneItemAttributeTag":
			value = EAction.ModifySceneItemAttributeTag;
			return true;
		case "ClientModifyTargetTag":
			value = EAction.ClientModifyTargetTag;
			return true;
		case "ToggleMapMarkState":
			value = EAction.ToggleMapMarkState;
			return true;
		case "FocusOnMapMark":
			value = EAction.FocusOnMapMark;
			return true;
		case "ToggleHighlightExploreUi":
			value = EAction.ToggleHighlightExploreUi;
			return true;
		case "EnableTemporaryTeleport":
			value = EAction.EnableTemporaryTeleport;
			return true;
		case "SetTeleControl":
			value = EAction.SetTeleControl;
			return true;
		case "ActiveAntiGravitySafePoint":
			value = EAction.ActiveAntiGravitySafePoint;
			return true;
		case "TriggerSpecificScanEffect":
			value = EAction.TriggerSpecificScanEffect;
			return true;
		case "SendClientEvent":
			value = EAction.SendClientEvent;
			return true;
		case "ClearFishingCabinInSaleItems":
			value = EAction.ClearFishingCabinInSaleItems;
			return true;
		case "AcceptFishingEntrust":
			value = EAction.AcceptFishingEntrust;
			return true;
		case "DestroyFishingBoat":
			value = EAction.DestroyFishingBoat;
			return true;
		case "SlideRailStart":
			value = EAction.SlideRailStart;
			return true;
		case "SlideRailEnd":
			value = EAction.SlideRailEnd;
			return true;
		case "SlidePerformStart":
			value = EAction.SlidePerformStart;
			return true;
		case "BvbSendSystemEvent":
			value = EAction.BvbSendSystemEvent;
			return true;
		case "BvbSendAiEvent":
			value = EAction.BvbSendAiEvent;
			return true;
		case "BvbPlayDialog":
			value = EAction.BvbPlayDialog;
			return true;
		case "BvbPlayerOperationConstraint":
			value = EAction.BvbPlayerOperationConstraint;
			return true;
		case "BvbSkipChallenge":
			value = EAction.BvbSkipChallenge;
			return true;
		case "SetSpineAnimation":
			value = EAction.SetSpineAnimation;
			return true;
		case "ChangeEntityCamp":
			value = EAction.ChangeEntityCamp;
			return true;
		case "TrapDefenseChangeMiniMap":
			value = EAction.TrapDefenseChangeMiniMap;
			return true;
		case "TrapDefensePlayerOperationConstraint":
			value = EAction.TrapDefensePlayerOperationConstraint;
			return true;
		case "RogueGotoNextFloor":
			value = EAction.RogueGotoNextFloor;
			return true;
		case "RogueSelectRoom":
			value = EAction.RogueSelectRoom;
			return true;
		case "RogueActivatePortal":
			value = EAction.RogueActivatePortal;
			return true;
		case "RogueReceiveReward":
			value = EAction.RogueReceiveReward;
			return true;
		case "ExecRiskHarvestEffect":
			value = EAction.ExecRiskHarvestEffect;
			return true;
		case "MowingTowerGotoNextFloor":
			value = EAction.MowingTowerGotoNextFloor;
			return true;
		case "SlashAndTowerGotoNextFloor":
			value = EAction.SlashAndTowerGotoNextFloor;
			return true;
		case "RoleTowerGotoNextFloor":
			value = EAction.RoleTowerGotoNextFloor;
			return true;
		case "DangoAbyssActivatePortal":
			value = EAction.DangoAbyssActivatePortal;
			return true;
		case "DangoAbyssGotoNextFloor":
			value = EAction.DangoAbyssGotoNextFloor;
			return true;
		case "DangoAbyssCreateRewardTreasureBox":
			value = EAction.DangoAbyssCreateRewardTreasureBox;
			return true;
		case "DangoAbyssReceiveReward":
			value = EAction.DangoAbyssReceiveReward;
			return true;
		case "RoverRogueRoomFinish":
			value = EAction.RoverRogueRoomFinish;
			return true;
		case "RoverRogueActivate":
			value = EAction.RoverRogueActivate;
			return true;
		case "RoverRogueCreateRoomReward":
			value = EAction.RoverRogueCreateRoomReward;
			return true;
		case "EnableActor":
			value = EAction.EnableActor;
			return true;
		case "ModifyActorMaterial":
			value = EAction.ModifyActorMaterial;
			return true;
		case "SpecialOpModifyActorMaterialParamBySplineProgress":
			value = EAction.SpecialOpModifyActorMaterialParamBySplineProgress;
			return true;
		case "ModifyActorMedia":
			value = EAction.ModifyActorMedia;
			return true;
		case "ToggleAirWall":
			value = EAction.ToggleAirWall;
			return true;
		case "SetDataLayerTransitions":
			value = EAction.SetDataLayerTransitions;
			return true;
		case "TriggerCameraShake":
			value = EAction.TriggerCameraShake;
			return true;
		case "TriggerGamepadShake":
			value = EAction.TriggerGamepadShake;
			return true;
		case "CreatePrefab":
			value = EAction.CreatePrefab;
			return true;
		case "DestroyPrefab":
			value = EAction.DestroyPrefab;
			return true;
		case "ExecBattleAction":
			value = EAction.ExecBattleAction;
			return true;
		case "ExecClientBattleAction":
			value = EAction.ExecClientBattleAction;
			return true;
		case "RecoverDurability":
			value = EAction.RecoverDurability;
			return true;
		case "SetRegionConfig":
			value = EAction.SetRegionConfig;
			return true;
		case "SetJigsawItem":
			value = EAction.SetJigsawItem;
			return true;
		case "SetJigsawFoundation":
			value = EAction.SetJigsawFoundation;
			return true;
		case "ResetEntity":
			value = EAction.ResetEntity;
			return true;
		case "PlayDynamicSettlement":
			value = EAction.PlayDynamicSettlement;
			return true;
		case "SetInteractionLockState":
			value = EAction.SetInteractionLockState;
			return true;
		case "FinishCondition":
			value = EAction.FinishCondition;
			return true;
		case "ClearEntityVisibleTag":
			value = EAction.ClearEntityVisibleTag;
			return true;
		case "SetEntityPos":
			value = EAction.SetEntityPos;
			return true;
		case "ResetEntityPos":
			value = EAction.ResetEntityPos;
			return true;
		case "ServerSetPlayerPos":
			value = EAction.ServerSetPlayerPos;
			return true;
		case "FixTeleControllerPos":
			value = EAction.FixTeleControllerPos;
			return true;
		case "CustomJson":
			value = EAction.CustomJson;
			return true;
		case "FixFoundationRelation":
			value = EAction.FixFoundationRelation;
			return true;
		case "FixShowTargetRange":
			value = EAction.FixShowTargetRange;
			return true;
		case "TraceCurrentQuest":
			value = EAction.TraceCurrentQuest;
			return true;
		case "ForceOccupations":
			value = EAction.ForceOccupations;
			return true;
		case "ServerForceEnableLevelPlay":
			value = EAction.ServerForceEnableLevelPlay;
			return true;
		case "TeleportDungeonPos":
			value = EAction.TeleportDungeonPos;
			return true;
		case "SetTimeScale":
			value = EAction.SetTimeScale;
			return true;
		case "FixGetItem":
			value = EAction.FixGetItem;
			return true;
		case "SetAudioState":
			value = EAction.SetAudioState;
			return true;
		case "PerformerAiSplineMove":
			value = EAction.PerformerAiSplineMove;
			return true;
		case "PerformerAiMoveTo":
			value = EAction.PerformerAiMoveTo;
			return true;
		case "EnterPatrolState":
			value = EAction.EnterPatrolState;
			return true;
		case "PerformAiHideSelf":
			value = EAction.PerformAiHideSelf;
			return true;
		case "ExecResurrection":
			value = EAction.ExecResurrection;
			return true;
		case "HideSpecificEntities":
			value = EAction.HideSpecificEntities;
			return true;
		case "ShowSpecificEntities":
			value = EAction.ShowSpecificEntities;
			return true;
		case "HideTargetRange":
			value = EAction.HideTargetRange;
			return true;
		case "ShowTargetRange":
			value = EAction.ShowTargetRange;
			return true;
		case "HideGroup":
			value = EAction.HideGroup;
			return true;
		case "ShowHidedGroup":
			value = EAction.ShowHidedGroup;
			return true;
		case "ReignsSetPropertyVisible":
			value = EAction.ReignsSetPropertyVisible;
			return true;
		case "ReignsChangeBackground":
			value = EAction.ReignsChangeBackground;
			return true;
		case "ReignsChangePlayerName":
			value = EAction.ReignsChangePlayerName;
			return true;
		case "ReignsCallCard":
			value = EAction.ReignsCallCard;
			return true;
		case "ReignsTriggerGuide":
			value = EAction.ReignsTriggerGuide;
			return true;
		case "ReignsAddBuff":
			value = EAction.ReignsAddBuff;
			return true;
		case "ReignsCheckSettle":
			value = EAction.ReignsCheckSettle;
			return true;
		case "HonamiStoryInteractPickUp":
			value = EAction.HonamiStoryInteractPickUp;
			return true;
		case "HonamiStoryReceiveCorruptedChestReward":
			value = EAction.HonamiStoryReceiveCorruptedChestReward;
			return true;
		case "HonamiStoryActivateSafeEvacuation":
			value = EAction.HonamiStoryActivateSafeEvacuation;
			return true;
		case "HonamiStoryGetItem":
			value = EAction.HonamiStoryGetItem;
			return true;
		case "HonamiStorySetFormation":
			value = EAction.HonamiStorySetFormation;
			return true;
		case "InfrActivityUpgradeInfrastructure":
			value = EAction.InfrActivityUpgradeInfrastructure;
			return true;
		case "SetNpcGroupPerform":
			value = EAction.SetNpcGroupPerform;
			return true;
		case "RemoveNpcGroupPerform":
			value = EAction.RemoveNpcGroupPerform;
			return true;
		case "EnableEntityLookAt":
			value = EAction.EnableEntityLookAt;
			return true;
		case "DisableEntityLookAt":
			value = EAction.DisableEntityLookAt;
			return true;
		case "OverrideAiBehaviorTree":
			value = EAction.OverrideAiBehaviorTree;
			return true;
		case "RestoreAiBehaviorTree":
			value = EAction.RestoreAiBehaviorTree;
			return true;
		case "FlowDefineNpcGroupPerform":
			value = EAction.FlowDefineNpcGroupPerform;
			return true;
		case "SeqEventAddTagToSelf":
			value = EAction.SeqEventAddTagToSelf;
			return true;
		case "SeqEventFireBullet":
			value = EAction.SeqEventFireBullet;
			return true;
		case "SetMotorSpeed":
			value = EAction.SetMotorSpeed;
			return true;
		case "StartMotorCruise":
			value = EAction.StartMotorCruise;
			return true;
		case "StopMotorCruise":
			value = EAction.StopMotorCruise;
			return true;
		case "DriveMotorInSpecConfig":
			value = EAction.DriveMotorInSpecConfig;
			return true;
		case "MotorSoarInWindField":
			value = EAction.MotorSoarInWindField;
			return true;
		case "CollectSunSpirit":
			value = EAction.CollectSunSpirit;
			return true;
		case "PerformSunSpiritGearRoundTrip":
			value = EAction.PerformSunSpiritGearRoundTrip;
			return true;
		case "TriggerDeadeyeMode":
			value = EAction.TriggerDeadeyeMode;
			return true;
		case "OpenSystemBoardWithReturn":
			value = EAction.OpenSystemBoardWithReturn;
			return true;
		case "ResumeSystemRewardPopup":
			value = EAction.ResumeSystemRewardPopup;
			return true;
		case "SummonEntity":
			value = EAction.SummonEntity;
			return true;
		case "DestroySummonedEntities":
			value = EAction.DestroySummonedEntities;
			return true;
		case "SetupMoraleSystem":
			value = EAction.SetupMoraleSystem;
			return true;
		case "GiantToggleModel":
			value = EAction.GiantToggleModel;
			return true;
		case "GiantTriggerResponse":
			value = EAction.GiantTriggerResponse;
			return true;
		case "ActivateGiantTotalProgressNode":
			value = EAction.ActivateGiantTotalProgressNode;
			return true;
		case "RunActorCustomEvent":
			value = EAction.RunActorCustomEvent;
			return true;
		case "RequestSystemFunction":
			value = EAction.RequestSystemFunction;
			return true;
		case "PlayWalkingOverlayMontage":
			value = EAction.PlayWalkingOverlayMontage;
			return true;
		case "ChangeNpcAbpState":
			value = EAction.ChangeNpcAbpState;
			return true;
		case "CloseWalkingOverlayMontage":
			value = EAction.CloseWalkingOverlayMontage;
			return true;
		case "SetSkillButtonEffect":
			value = EAction.SetSkillButtonEffect;
			return true;
		case "ScanEnrichmentArea":
			value = EAction.ScanEnrichmentArea;
			return true;
		case "TriggerSystemRandomPlot":
			value = EAction.TriggerSystemRandomPlot;
			return true;
		case "SetAudioEnable":
			value = EAction.SetAudioEnable;
			return true;
		case "PhoneSystemInteract":
			value = EAction.PhoneSystemInteract;
			return true;
		case "RollBlockGetReward":
			value = EAction.RollBlockGetReward;
			return true;
		case "EnterMovieMode":
			value = EAction.EnterMovieMode;
			return true;
		case "ExitMovieMode":
			value = EAction.ExitMovieMode;
			return true;
		case "StartRoadNetworkNavigation":
			value = EAction.StartRoadNetworkNavigation;
			return true;
		case "SetWayOccupancyState":
			value = EAction.SetWayOccupancyState;
			return true;
		case "SendSceneActorsEvent":
			value = EAction.SendSceneActorsEvent;
			return true;
		case "ExecBpActorFunc":
			value = EAction.ExecBpActorFunc;
			return true;
		case "ResetPlayerPosWithPresentation":
			value = EAction.ResetPlayerPosWithPresentation;
			return true;
		case "PlayerLookTowards":
			value = EAction.PlayerLookTowards;
			return true;
		case "DrinksRollRoleRequirement":
			value = EAction.DrinksRollRoleRequirement;
			return true;
		case "SetBlendAnim":
			value = EAction.SetBlendAnim;
			return true;
		case "ReportTrackingEvent":
			value = EAction.ReportTrackingEvent;
			return true;
		case "TetrisThrowBlock":
			value = EAction.TetrisThrowBlock;
			return true;
		case "TetrisGameComplete":
			value = EAction.TetrisGameComplete;
			return true;
		case "TetrisTriggerDelayFall":
			value = EAction.TetrisTriggerDelayFall;
			return true;
		case "BossPilingRandomBuff":
			value = EAction.BossPilingRandomBuff;
			return true;
		case "BossPilingEnterNextInst":
			value = EAction.BossPilingEnterNextInst;
			return true;
		case "DollGrabItemDelivery":
			value = EAction.DollGrabItemDelivery;
			return true;
		case "AvgPlayRoleAction":
			value = EAction.AvgPlayRoleAction;
			return true;
		case "AvgMoveRole":
			value = EAction.AvgMoveRole;
			return true;
		case "AvgFocusRole":
			value = EAction.AvgFocusRole;
			return true;
		case "AvgShakeUi":
			value = EAction.AvgShakeUi;
			return true;
		case "DestroyDynamicEntities":
			value = EAction.DestroyDynamicEntities;
			return true;
		case "SheriffUnlockClue":
			value = EAction.SheriffUnlockClue;
			return true;
		case "SheriffUnlockProgress":
			value = EAction.SheriffUnlockProgress;
			return true;
		case "SheriffChangeCriminalState":
			value = EAction.SheriffChangeCriminalState;
			return true;
		case "SheriffChangeCriminalIdentity":
			value = EAction.SheriffChangeCriminalIdentity;
			return true;
		case "SheriffUnlockEnding":
			value = EAction.SheriffUnlockEnding;
			return true;
		case "SetSubScreenMode":
			value = EAction.SetSubScreenMode;
			return true;
		case "ClientSetSeasonState":
			value = EAction.ClientSetSeasonState;
			return true;
		case "SeasonWeatherSetRotationLock":
			value = EAction.SeasonWeatherSetRotationLock;
			return true;
		case "SeasonWeatherChangeTo":
			value = EAction.SeasonWeatherChangeTo;
			return true;
		case "SeasonWeatherUnlockSpecial":
			value = EAction.SeasonWeatherUnlockSpecial;
			return true;
		case "ToggleDragActorPlay":
			value = EAction.ToggleDragActorPlay;
			return true;
		case "SetTargetElementalAbility":
			value = EAction.SetTargetElementalAbility;
			return true;
		case "ToggleEntityElementalAbility":
			value = EAction.ToggleEntityElementalAbility;
			return true;
		case "CaptureElementalBox":
			value = EAction.CaptureElementalBox;
			return true;
		case "ChangeElementalBoxState":
			value = EAction.ChangeElementalBoxState;
			return true;
		case "SetElementalBoxToTarget":
			value = EAction.SetElementalBoxToTarget;
			return true;
		case "DarkTideExecutePoisonCircle":
			value = EAction.DarkTideExecutePoisonCircle;
			return true;
		case "DarkTideSetMapMarkState":
			value = EAction.DarkTideSetMapMarkState;
			return true;
		case "DarkTideSwitchStage":
			value = EAction.DarkTideSwitchStage;
			return true;
		case "DarkTideInteractPickUp":
			value = EAction.DarkTideInteractPickUp;
			return true;
		case "DarkTideRecoverHpPotion":
			value = EAction.DarkTideRecoverHpPotion;
			return true;
		case "DarkTideRaiseHpPotionLimit":
			value = EAction.DarkTideRaiseHpPotionLimit;
			return true;
		case "DarkTideRefreshBuff":
			value = EAction.DarkTideRefreshBuff;
			return true;
		case "DarkTideApplyRewardEffect":
			value = EAction.DarkTideApplyRewardEffect;
			return true;
		case "DarkTideReceiveChestReward":
			value = EAction.DarkTideReceiveChestReward;
			return true;
		case "DarkTideCreateDropBox":
			value = EAction.DarkTideCreateDropBox;
			return true;
		case "OverrideAbpAnimScheme":
			value = EAction.OverrideAbpAnimScheme;
			return true;
		case "HandBookModifySystemProgress":
			value = EAction.HandBookModifySystemProgress;
			return true;
		case "ClientExecEntityPrefabAction":
			value = EAction.ClientExecEntityPrefabAction;
			return true;
		case "LiveSetUi":
			value = EAction.LiveSetUi;
			return true;
		case "LiveSetDanmaku":
			value = EAction.LiveSetDanmaku;
			return true;
		case "LiveSetParam":
			value = EAction.LiveSetParam;
			return true;
		case "LiveSetSc":
			value = EAction.LiveSetSc;
			return true;
		default:
			value = EAction.Undefined;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[429]
		{
			"Undefined", "Activate", "AccpetCurrentQuest", "AddFlowInteractOption", "SetTime", "AwakeEntity", "CalculateVar", "RandomVar", "CallByCondition", "CallFunction",
			"CameraLookAt", "StopCameraLookAt", "EnableHostility", "ChangeActorState", "ChangeBehaviorState", "ChangeEntityState", "ChangeNpcPerformState", "ChangeInteractOptionText", "ChangeOtherState", "ChangeRandomState",
			"ChangeState", "Collect", "CompleteChildQuest", "Destroy", "DestroyAllChild", "DestroyEntity", "DestroySelf", "DoCalculate", "EnableFunction", "EnableClientFunction",
			"FaceToPos", "FinishDoInteract", "FinishState", "FinishTalk", "GetItem", "DestroyQuestItem", "GuideTrigger", "CompleteGuide", "Invoke", "JumpTalk",
			"Log", "MoveToPos", "MoveWithSpline", "NewMoveWithSpline", "StopNewMoveWithSpline", "CharacterMoveToPoint", "PlayerMoveToPoint", "NpcMoveToPoint", "AssistCharacterMoveToPoint", "OpenSystemBoard",
			"OpenSystemFunction", "PlayCustomSequence", "PlayerLookAt", "EntityLookAt", "EntityTurnTo", "CharacterLookAt", "PlayFlow", "PlayMovie", "PlayEffect", "PlayEffect2",
			"RemoveEffect", "PlayMontage", "PlayRegisteredMontage", "PlaySequenceData", "PlayerInput", "Prompt", "AddPlayBubble", "PlayBubble", "ClearPlayBubble", "EnableAI",
			"RemoveFlowInteractOption", "SendNpcMail", "SetBehaviorIsPaused", "SetCameraMode", "SetEntityVisible", "SetEntityClientVisible", "SetEntityClientVisibleSave", "SetHeadIconVisible", "SetMoveSpeed", "SetNumberVar",
			"SetPlotMode", "SetPos", "SetVar", "SetActorVar", "ShowCenterText", "ShowMessage", "ShowTalk", "ModifySceneUiSubtitle", "SimpleMove", "SpawnChild",
			"SpawnEntity", "SyncVarToActorState", "Wait", "ModifyEntityDecoration", "AddBuffToEntity", "AddBuffToPlayer", "AddBuffToFollowShooter", "LockEntity", "UnlockEntity", "SetForceLock",
			"SetAreaState", "SetWuYinQuState", "RemoveBuffFromEntity", "RemoveBuffFromPlayer", "SetPlayerMoveControl", "UnlockTeleportTrigger", "ChangeTeamPosition", "ClientChangeTeamPosition", "ClaimLevelPlayReward", "ClaimDynamicEntityReward",
			"SetReviveRegion", "PromptQuestChapterUI", "FireBullet", "FireBulletEffect", "SetAssistCharacterPos", "SetPlayerPos", "ClientSetPlayerPos", "ClientPreEnableSubLevels", "ChangeSelfEntityState", "InterludeActions",
			"AddBuffToTriggeredEntity", "RemoveBuffToTriggeredEntity", "DetectTrigger", "ItemFoundationMatch", "SetBattleState", "WaitBattleCondition", "SendBattleTag", "UnlockSystemItem", "ClientUnlockAchievementSystemItem", "RunActions",
			"CommonTip", "EndCommonTip", "CommonTip2", "EnableNearbyTracking", "EnableLevelPlay", "UnLimitPlayerOperation", "LimitPlayerOperation", "SetPlayerOperationRestriction", "ClientSetPlayerOperationRestriction", "LeisureInteract",
			"NpcLeisureInteract", "ChangePhantom", "RestorePhantom", "TakePlotPhoto", "OpenQte", "Preload", "RemovePreloadResource", "ExecAlertSystemAction", "RecordDungeonEvent", "ResetLevelPlay",
			"SetAreaTimeState", "GetRewardByInteract", "WaitUntilLevelSequenceReachMark", "EnableKey4Func", "OpenQuickHackSystem", "GuestOperateUiAnimation", "VehicleEnter", "VehicleEnterNpc", "VehicleExitPlayer", "VehicleExitNpc",
			"VehicleTeleport", "ClientVehicleTeleport", "VehiclePlayPassengerVoice", "VehicleWaterfallClimbing", "TeleportToAndEnterVehicle", "VehicleMoveWithPathLine", "VehicleSprint", "VehicleSetSpeedImmediately", "TeleportDungeon", "SettlementDungeon",
			"ClaimDungeonReward", "ExitDungeon", "UnlockDungeonEntry", "FinishDungeon", "StopUiScreenEffect", "StartFlowTemplate", "BeginFlowTemplate", "ChangeFlowTemplate", "SetFlowTemplate", "EndFlowTemplate",
			"CloseFlowTemplate", "SendAiEvent", "FadeInScreen", "FadeOutScreen", "ChangeFightTeam", "ManualOccupations", "AddTrialCharacter", "UpdateTrialCharacter", "RestoreTrialCharacter", "RemoveTrialCharacter",
			"AddGuestCharacter", "RemoveGuestCharacter", "AddTrialFollowShooter", "RemoveTrialFollowShooter", "EnableFollowShooterAbility", "FollowShooterLeisureInteract", "ClientFollowShooterLeisureInteract", "DestroyQuest", "SetCameraAnim", "RotatorEntity",
			"TraceSpline", "ToggleScanSplineEffect", "ChangeTimer", "ToggleTimerPauseState", "EnableSystem", "PostAkEvent", "MoveSceneItem", "StopSceneItemMove", "ChangeLiftTarget", "HideByRangeInFlow",
			"ShowAllHidedGroupInFlow", "OpenSimpleGameplay", "ToggleRideFlyingCarUiGameplay", "ChangeActorTalker", "SwitchSubLevels", "SwitchDataLayers", "ActivateResetPoint", "TeleportToLatestResetPoint", "SetWeather", "SetTimeLockState",
			"SetWeatherLockState", "AdjustPlayerCamera", "AdjustPlayerCameraGravity", "RestorePlayerCameraAdjustment", "EnterMovieCamera", "ExitMovieCamera", "ResetPlayerCameraFocus", "UsePhantomSkill", "ChangePhantomFormation", "RestorePhantomFormation",
			"EnterOrbitalCamera", "ExitOrbitalCamera", "EnableSplineMoveModel", "SetSportsState", "PlayLevelSequence", "EnableTakePhotoClip", "SetExploreState", "EnableAoiNotify", "ChangeEntityPrefabPerformance", "ModifySceneItemAttributeTag",
			"ClientModifyTargetTag", "ToggleMapMarkState", "FocusOnMapMark", "ToggleHighlightExploreUi", "EnableTemporaryTeleport", "SetTeleControl", "ActiveAntiGravitySafePoint", "TriggerSpecificScanEffect", "SendClientEvent", "ClearFishingCabinInSaleItems",
			"AcceptFishingEntrust", "DestroyFishingBoat", "SlideRailStart", "SlideRailEnd", "SlidePerformStart", "BvbSendSystemEvent", "BvbSendAiEvent", "BvbPlayDialog", "BvbPlayerOperationConstraint", "BvbSkipChallenge",
			"SetSpineAnimation", "ChangeEntityCamp", "TrapDefenseChangeMiniMap", "TrapDefensePlayerOperationConstraint", "RogueGotoNextFloor", "RogueSelectRoom", "RogueActivatePortal", "RogueReceiveReward", "ExecRiskHarvestEffect", "MowingTowerGotoNextFloor",
			"SlashAndTowerGotoNextFloor", "RoleTowerGotoNextFloor", "DangoAbyssActivatePortal", "DangoAbyssGotoNextFloor", "DangoAbyssCreateRewardTreasureBox", "DangoAbyssReceiveReward", "RoverRogueRoomFinish", "RoverRogueActivate", "RoverRogueCreateRoomReward", "EnableActor",
			"ModifyActorMaterial", "SpecialOpModifyActorMaterialParamBySplineProgress", "ModifyActorMedia", "ToggleAirWall", "SetDataLayerTransitions", "TriggerCameraShake", "TriggerGamepadShake", "CreatePrefab", "DestroyPrefab", "ExecBattleAction",
			"ExecClientBattleAction", "RecoverDurability", "SetRegionConfig", "SetJigsawItem", "SetJigsawFoundation", "ResetEntity", "PlayDynamicSettlement", "SetInteractionLockState", "FinishCondition", "ClearEntityVisibleTag",
			"SetEntityPos", "ResetEntityPos", "ServerSetPlayerPos", "FixTeleControllerPos", "CustomJson", "FixFoundationRelation", "FixShowTargetRange", "TraceCurrentQuest", "ForceOccupations", "ServerForceEnableLevelPlay",
			"TeleportDungeonPos", "SetTimeScale", "FixGetItem", "SetAudioState", "PerformerAiSplineMove", "PerformerAiMoveTo", "EnterPatrolState", "PerformAiHideSelf", "ExecResurrection", "HideSpecificEntities",
			"ShowSpecificEntities", "HideTargetRange", "ShowTargetRange", "HideGroup", "ShowHidedGroup", "ReignsSetPropertyVisible", "ReignsChangeBackground", "ReignsChangePlayerName", "ReignsCallCard", "ReignsTriggerGuide",
			"ReignsAddBuff", "ReignsCheckSettle", "HonamiStoryInteractPickUp", "HonamiStoryReceiveCorruptedChestReward", "HonamiStoryActivateSafeEvacuation", "HonamiStoryGetItem", "HonamiStorySetFormation", "InfrActivityUpgradeInfrastructure", "SetNpcGroupPerform", "RemoveNpcGroupPerform",
			"EnableEntityLookAt", "DisableEntityLookAt", "OverrideAiBehaviorTree", "RestoreAiBehaviorTree", "FlowDefineNpcGroupPerform", "SeqEventAddTagToSelf", "SeqEventFireBullet", "SetMotorSpeed", "StartMotorCruise", "StopMotorCruise",
			"DriveMotorInSpecConfig", "MotorSoarInWindField", "CollectSunSpirit", "PerformSunSpiritGearRoundTrip", "TriggerDeadeyeMode", "OpenSystemBoardWithReturn", "ResumeSystemRewardPopup", "SummonEntity", "DestroySummonedEntities", "SetupMoraleSystem",
			"GiantToggleModel", "GiantTriggerResponse", "ActivateGiantTotalProgressNode", "RunActorCustomEvent", "RequestSystemFunction", "PlayWalkingOverlayMontage", "ChangeNpcAbpState", "CloseWalkingOverlayMontage", "SetSkillButtonEffect", "ScanEnrichmentArea",
			"TriggerSystemRandomPlot", "SetAudioEnable", "PhoneSystemInteract", "RollBlockGetReward", "EnterMovieMode", "ExitMovieMode", "StartRoadNetworkNavigation", "SetWayOccupancyState", "SendSceneActorsEvent", "ExecBpActorFunc",
			"ResetPlayerPosWithPresentation", "PlayerLookTowards", "DrinksRollRoleRequirement", "SetBlendAnim", "ReportTrackingEvent", "TetrisThrowBlock", "TetrisGameComplete", "TetrisTriggerDelayFall", "BossPilingRandomBuff", "BossPilingEnterNextInst",
			"DollGrabItemDelivery", "AvgPlayRoleAction", "AvgMoveRole", "AvgFocusRole", "AvgShakeUi", "DestroyDynamicEntities", "SheriffUnlockClue", "SheriffUnlockProgress", "SheriffChangeCriminalState", "SheriffChangeCriminalIdentity",
			"SheriffUnlockEnding", "SetSubScreenMode", "ClientSetSeasonState", "SeasonWeatherSetRotationLock", "SeasonWeatherChangeTo", "SeasonWeatherUnlockSpecial", "ToggleDragActorPlay", "SetTargetElementalAbility", "ToggleEntityElementalAbility", "CaptureElementalBox",
			"ChangeElementalBoxState", "SetElementalBoxToTarget", "DarkTideExecutePoisonCircle", "DarkTideSetMapMarkState", "DarkTideSwitchStage", "DarkTideInteractPickUp", "DarkTideRecoverHpPotion", "DarkTideRaiseHpPotionLimit", "DarkTideRefreshBuff", "DarkTideApplyRewardEffect",
			"DarkTideReceiveChestReward", "DarkTideCreateDropBox", "OverrideAbpAnimScheme", "HandBookModifySystemProgress", "ClientExecEntityPrefabAction", "LiveSetUi", "LiveSetDanmaku", "LiveSetParam", "LiveSetSc"
		};
	}

	public static EAction[] GetValues()
	{
		return new EAction[429]
		{
			EAction.Undefined,
			EAction.Activate,
			EAction.AccpetCurrentQuest,
			EAction.AddFlowInteractOption,
			EAction.SetTime,
			EAction.AwakeEntity,
			EAction.CalculateVar,
			EAction.RandomVar,
			EAction.CallByCondition,
			EAction.CallFunction,
			EAction.CameraLookAt,
			EAction.StopCameraLookAt,
			EAction.EnableHostility,
			EAction.ChangeActorState,
			EAction.ChangeBehaviorState,
			EAction.ChangeEntityState,
			EAction.ChangeNpcPerformState,
			EAction.ChangeInteractOptionText,
			EAction.ChangeOtherState,
			EAction.ChangeRandomState,
			EAction.ChangeState,
			EAction.Collect,
			EAction.CompleteChildQuest,
			EAction.Destroy,
			EAction.DestroyAllChild,
			EAction.DestroyEntity,
			EAction.DestroySelf,
			EAction.DoCalculate,
			EAction.EnableFunction,
			EAction.EnableClientFunction,
			EAction.FaceToPos,
			EAction.FinishDoInteract,
			EAction.FinishState,
			EAction.FinishTalk,
			EAction.GetItem,
			EAction.DestroyQuestItem,
			EAction.GuideTrigger,
			EAction.CompleteGuide,
			EAction.Invoke,
			EAction.JumpTalk,
			EAction.Log,
			EAction.MoveToPos,
			EAction.MoveWithSpline,
			EAction.NewMoveWithSpline,
			EAction.StopNewMoveWithSpline,
			EAction.CharacterMoveToPoint,
			EAction.PlayerMoveToPoint,
			EAction.NpcMoveToPoint,
			EAction.AssistCharacterMoveToPoint,
			EAction.OpenSystemBoard,
			EAction.OpenSystemFunction,
			EAction.PlayCustomSequence,
			EAction.PlayerLookAt,
			EAction.EntityLookAt,
			EAction.EntityTurnTo,
			EAction.CharacterLookAt,
			EAction.PlayFlow,
			EAction.PlayMovie,
			EAction.PlayEffect,
			EAction.PlayEffect2,
			EAction.RemoveEffect,
			EAction.PlayMontage,
			EAction.PlayRegisteredMontage,
			EAction.PlaySequenceData,
			EAction.PlayerInput,
			EAction.Prompt,
			EAction.AddPlayBubble,
			EAction.PlayBubble,
			EAction.ClearPlayBubble,
			EAction.EnableAI,
			EAction.RemoveFlowInteractOption,
			EAction.SendNpcMail,
			EAction.SetBehaviorIsPaused,
			EAction.SetCameraMode,
			EAction.SetEntityVisible,
			EAction.SetEntityClientVisible,
			EAction.SetEntityClientVisibleSave,
			EAction.SetHeadIconVisible,
			EAction.SetMoveSpeed,
			EAction.SetNumberVar,
			EAction.SetPlotMode,
			EAction.SetPos,
			EAction.SetVar,
			EAction.SetActorVar,
			EAction.ShowCenterText,
			EAction.ShowMessage,
			EAction.ShowTalk,
			EAction.ModifySceneUiSubtitle,
			EAction.SimpleMove,
			EAction.SpawnChild,
			EAction.SpawnEntity,
			EAction.SyncVarToActorState,
			EAction.Wait,
			EAction.ModifyEntityDecoration,
			EAction.AddBuffToEntity,
			EAction.AddBuffToPlayer,
			EAction.AddBuffToFollowShooter,
			EAction.LockEntity,
			EAction.UnlockEntity,
			EAction.SetForceLock,
			EAction.SetAreaState,
			EAction.SetWuYinQuState,
			EAction.RemoveBuffFromEntity,
			EAction.RemoveBuffFromPlayer,
			EAction.SetPlayerMoveControl,
			EAction.UnlockTeleportTrigger,
			EAction.ChangeTeamPosition,
			EAction.ClientChangeTeamPosition,
			EAction.ClaimLevelPlayReward,
			EAction.ClaimDynamicEntityReward,
			EAction.SetReviveRegion,
			EAction.PromptQuestChapterUI,
			EAction.FireBullet,
			EAction.FireBulletEffect,
			EAction.SetAssistCharacterPos,
			EAction.SetPlayerPos,
			EAction.ClientSetPlayerPos,
			EAction.ClientPreEnableSubLevels,
			EAction.ChangeSelfEntityState,
			EAction.InterludeActions,
			EAction.AddBuffToTriggeredEntity,
			EAction.RemoveBuffToTriggeredEntity,
			EAction.DetectTrigger,
			EAction.ItemFoundationMatch,
			EAction.SetBattleState,
			EAction.WaitBattleCondition,
			EAction.SendBattleTag,
			EAction.UnlockSystemItem,
			EAction.ClientUnlockAchievementSystemItem,
			EAction.RunActions,
			EAction.CommonTip,
			EAction.EndCommonTip,
			EAction.CommonTip2,
			EAction.EnableNearbyTracking,
			EAction.EnableLevelPlay,
			EAction.UnLimitPlayerOperation,
			EAction.LimitPlayerOperation,
			EAction.SetPlayerOperationRestriction,
			EAction.ClientSetPlayerOperationRestriction,
			EAction.LeisureInteract,
			EAction.NpcLeisureInteract,
			EAction.ChangePhantom,
			EAction.RestorePhantom,
			EAction.TakePlotPhoto,
			EAction.OpenQte,
			EAction.Preload,
			EAction.RemovePreloadResource,
			EAction.ExecAlertSystemAction,
			EAction.RecordDungeonEvent,
			EAction.ResetLevelPlay,
			EAction.SetAreaTimeState,
			EAction.GetRewardByInteract,
			EAction.WaitUntilLevelSequenceReachMark,
			EAction.EnableKey4Func,
			EAction.OpenQuickHackSystem,
			EAction.GuestOperateUiAnimation,
			EAction.VehicleEnter,
			EAction.VehicleEnterNpc,
			EAction.VehicleExitPlayer,
			EAction.VehicleExitNpc,
			EAction.VehicleTeleport,
			EAction.ClientVehicleTeleport,
			EAction.VehiclePlayPassengerVoice,
			EAction.VehicleWaterfallClimbing,
			EAction.TeleportToAndEnterVehicle,
			EAction.VehicleMoveWithPathLine,
			EAction.VehicleSprint,
			EAction.VehicleSetSpeedImmediately,
			EAction.TeleportDungeon,
			EAction.SettlementDungeon,
			EAction.ClaimDungeonReward,
			EAction.ExitDungeon,
			EAction.UnlockDungeonEntry,
			EAction.FinishDungeon,
			EAction.StopUiScreenEffect,
			EAction.StartFlowTemplate,
			EAction.BeginFlowTemplate,
			EAction.ChangeFlowTemplate,
			EAction.SetFlowTemplate,
			EAction.EndFlowTemplate,
			EAction.CloseFlowTemplate,
			EAction.SendAiEvent,
			EAction.FadeInScreen,
			EAction.FadeOutScreen,
			EAction.ChangeFightTeam,
			EAction.ManualOccupations,
			EAction.AddTrialCharacter,
			EAction.UpdateTrialCharacter,
			EAction.RestoreTrialCharacter,
			EAction.RemoveTrialCharacter,
			EAction.AddGuestCharacter,
			EAction.RemoveGuestCharacter,
			EAction.AddTrialFollowShooter,
			EAction.RemoveTrialFollowShooter,
			EAction.EnableFollowShooterAbility,
			EAction.FollowShooterLeisureInteract,
			EAction.ClientFollowShooterLeisureInteract,
			EAction.DestroyQuest,
			EAction.SetCameraAnim,
			EAction.RotatorEntity,
			EAction.TraceSpline,
			EAction.ToggleScanSplineEffect,
			EAction.ChangeTimer,
			EAction.ToggleTimerPauseState,
			EAction.EnableSystem,
			EAction.PostAkEvent,
			EAction.MoveSceneItem,
			EAction.StopSceneItemMove,
			EAction.ChangeLiftTarget,
			EAction.HideByRangeInFlow,
			EAction.ShowAllHidedGroupInFlow,
			EAction.OpenSimpleGameplay,
			EAction.ToggleRideFlyingCarUiGameplay,
			EAction.ChangeActorTalker,
			EAction.SwitchSubLevels,
			EAction.SwitchDataLayers,
			EAction.ActivateResetPoint,
			EAction.TeleportToLatestResetPoint,
			EAction.SetWeather,
			EAction.SetTimeLockState,
			EAction.SetWeatherLockState,
			EAction.AdjustPlayerCamera,
			EAction.AdjustPlayerCameraGravity,
			EAction.RestorePlayerCameraAdjustment,
			EAction.EnterMovieCamera,
			EAction.ExitMovieCamera,
			EAction.ResetPlayerCameraFocus,
			EAction.UsePhantomSkill,
			EAction.ChangePhantomFormation,
			EAction.RestorePhantomFormation,
			EAction.EnterOrbitalCamera,
			EAction.ExitOrbitalCamera,
			EAction.EnableSplineMoveModel,
			EAction.SetSportsState,
			EAction.PlayLevelSequence,
			EAction.EnableTakePhotoClip,
			EAction.SetExploreState,
			EAction.EnableAoiNotify,
			EAction.ChangeEntityPrefabPerformance,
			EAction.ModifySceneItemAttributeTag,
			EAction.ClientModifyTargetTag,
			EAction.ToggleMapMarkState,
			EAction.FocusOnMapMark,
			EAction.ToggleHighlightExploreUi,
			EAction.EnableTemporaryTeleport,
			EAction.SetTeleControl,
			EAction.ActiveAntiGravitySafePoint,
			EAction.TriggerSpecificScanEffect,
			EAction.SendClientEvent,
			EAction.ClearFishingCabinInSaleItems,
			EAction.AcceptFishingEntrust,
			EAction.DestroyFishingBoat,
			EAction.SlideRailStart,
			EAction.SlideRailEnd,
			EAction.SlidePerformStart,
			EAction.BvbSendSystemEvent,
			EAction.BvbSendAiEvent,
			EAction.BvbPlayDialog,
			EAction.BvbPlayerOperationConstraint,
			EAction.BvbSkipChallenge,
			EAction.SetSpineAnimation,
			EAction.ChangeEntityCamp,
			EAction.TrapDefenseChangeMiniMap,
			EAction.TrapDefensePlayerOperationConstraint,
			EAction.RogueGotoNextFloor,
			EAction.RogueSelectRoom,
			EAction.RogueActivatePortal,
			EAction.RogueReceiveReward,
			EAction.ExecRiskHarvestEffect,
			EAction.MowingTowerGotoNextFloor,
			EAction.SlashAndTowerGotoNextFloor,
			EAction.RoleTowerGotoNextFloor,
			EAction.DangoAbyssActivatePortal,
			EAction.DangoAbyssGotoNextFloor,
			EAction.DangoAbyssCreateRewardTreasureBox,
			EAction.DangoAbyssReceiveReward,
			EAction.RoverRogueRoomFinish,
			EAction.RoverRogueActivate,
			EAction.RoverRogueCreateRoomReward,
			EAction.EnableActor,
			EAction.ModifyActorMaterial,
			EAction.SpecialOpModifyActorMaterialParamBySplineProgress,
			EAction.ModifyActorMedia,
			EAction.ToggleAirWall,
			EAction.SetDataLayerTransitions,
			EAction.TriggerCameraShake,
			EAction.TriggerGamepadShake,
			EAction.CreatePrefab,
			EAction.DestroyPrefab,
			EAction.ExecBattleAction,
			EAction.ExecClientBattleAction,
			EAction.RecoverDurability,
			EAction.SetRegionConfig,
			EAction.SetJigsawItem,
			EAction.SetJigsawFoundation,
			EAction.ResetEntity,
			EAction.PlayDynamicSettlement,
			EAction.SetInteractionLockState,
			EAction.FinishCondition,
			EAction.ClearEntityVisibleTag,
			EAction.SetEntityPos,
			EAction.ResetEntityPos,
			EAction.ServerSetPlayerPos,
			EAction.FixTeleControllerPos,
			EAction.CustomJson,
			EAction.FixFoundationRelation,
			EAction.FixShowTargetRange,
			EAction.TraceCurrentQuest,
			EAction.ForceOccupations,
			EAction.ServerForceEnableLevelPlay,
			EAction.TeleportDungeonPos,
			EAction.SetTimeScale,
			EAction.FixGetItem,
			EAction.SetAudioState,
			EAction.PerformerAiSplineMove,
			EAction.PerformerAiMoveTo,
			EAction.EnterPatrolState,
			EAction.PerformAiHideSelf,
			EAction.ExecResurrection,
			EAction.HideSpecificEntities,
			EAction.ShowSpecificEntities,
			EAction.HideTargetRange,
			EAction.ShowTargetRange,
			EAction.HideGroup,
			EAction.ShowHidedGroup,
			EAction.ReignsSetPropertyVisible,
			EAction.ReignsChangeBackground,
			EAction.ReignsChangePlayerName,
			EAction.ReignsCallCard,
			EAction.ReignsTriggerGuide,
			EAction.ReignsAddBuff,
			EAction.ReignsCheckSettle,
			EAction.HonamiStoryInteractPickUp,
			EAction.HonamiStoryReceiveCorruptedChestReward,
			EAction.HonamiStoryActivateSafeEvacuation,
			EAction.HonamiStoryGetItem,
			EAction.HonamiStorySetFormation,
			EAction.InfrActivityUpgradeInfrastructure,
			EAction.SetNpcGroupPerform,
			EAction.RemoveNpcGroupPerform,
			EAction.EnableEntityLookAt,
			EAction.DisableEntityLookAt,
			EAction.OverrideAiBehaviorTree,
			EAction.RestoreAiBehaviorTree,
			EAction.FlowDefineNpcGroupPerform,
			EAction.SeqEventAddTagToSelf,
			EAction.SeqEventFireBullet,
			EAction.SetMotorSpeed,
			EAction.StartMotorCruise,
			EAction.StopMotorCruise,
			EAction.DriveMotorInSpecConfig,
			EAction.MotorSoarInWindField,
			EAction.CollectSunSpirit,
			EAction.PerformSunSpiritGearRoundTrip,
			EAction.TriggerDeadeyeMode,
			EAction.OpenSystemBoardWithReturn,
			EAction.ResumeSystemRewardPopup,
			EAction.SummonEntity,
			EAction.DestroySummonedEntities,
			EAction.SetupMoraleSystem,
			EAction.GiantToggleModel,
			EAction.GiantTriggerResponse,
			EAction.ActivateGiantTotalProgressNode,
			EAction.RunActorCustomEvent,
			EAction.RequestSystemFunction,
			EAction.PlayWalkingOverlayMontage,
			EAction.ChangeNpcAbpState,
			EAction.CloseWalkingOverlayMontage,
			EAction.SetSkillButtonEffect,
			EAction.ScanEnrichmentArea,
			EAction.TriggerSystemRandomPlot,
			EAction.SetAudioEnable,
			EAction.PhoneSystemInteract,
			EAction.RollBlockGetReward,
			EAction.EnterMovieMode,
			EAction.ExitMovieMode,
			EAction.StartRoadNetworkNavigation,
			EAction.SetWayOccupancyState,
			EAction.SendSceneActorsEvent,
			EAction.ExecBpActorFunc,
			EAction.ResetPlayerPosWithPresentation,
			EAction.PlayerLookTowards,
			EAction.DrinksRollRoleRequirement,
			EAction.SetBlendAnim,
			EAction.ReportTrackingEvent,
			EAction.TetrisThrowBlock,
			EAction.TetrisGameComplete,
			EAction.TetrisTriggerDelayFall,
			EAction.BossPilingRandomBuff,
			EAction.BossPilingEnterNextInst,
			EAction.DollGrabItemDelivery,
			EAction.AvgPlayRoleAction,
			EAction.AvgMoveRole,
			EAction.AvgFocusRole,
			EAction.AvgShakeUi,
			EAction.DestroyDynamicEntities,
			EAction.SheriffUnlockClue,
			EAction.SheriffUnlockProgress,
			EAction.SheriffChangeCriminalState,
			EAction.SheriffChangeCriminalIdentity,
			EAction.SheriffUnlockEnding,
			EAction.SetSubScreenMode,
			EAction.ClientSetSeasonState,
			EAction.SeasonWeatherSetRotationLock,
			EAction.SeasonWeatherChangeTo,
			EAction.SeasonWeatherUnlockSpecial,
			EAction.ToggleDragActorPlay,
			EAction.SetTargetElementalAbility,
			EAction.ToggleEntityElementalAbility,
			EAction.CaptureElementalBox,
			EAction.ChangeElementalBoxState,
			EAction.SetElementalBoxToTarget,
			EAction.DarkTideExecutePoisonCircle,
			EAction.DarkTideSetMapMarkState,
			EAction.DarkTideSwitchStage,
			EAction.DarkTideInteractPickUp,
			EAction.DarkTideRecoverHpPotion,
			EAction.DarkTideRaiseHpPotionLimit,
			EAction.DarkTideRefreshBuff,
			EAction.DarkTideApplyRewardEffect,
			EAction.DarkTideReceiveChestReward,
			EAction.DarkTideCreateDropBox,
			EAction.OverrideAbpAnimScheme,
			EAction.HandBookModifySystemProgress,
			EAction.ClientExecEntityPrefabAction,
			EAction.LiveSetUi,
			EAction.LiveSetDanmaku,
			EAction.LiveSetParam,
			EAction.LiveSetSc
		};
	}

	public static string[] GetNames()
	{
		return new string[429]
		{
			"Undefined", "Activate", "AccpetCurrentQuest", "AddFlowInteractOption", "SetTime", "AwakeEntity", "CalculateVar", "RandomVar", "CallByCondition", "CallFunction",
			"CameraLookAt", "StopCameraLookAt", "EnableHostility", "ChangeActorState", "ChangeBehaviorState", "ChangeEntityState", "ChangeNpcPerformState", "ChangeInteractOptionText", "ChangeOtherState", "ChangeRandomState",
			"ChangeState", "Collect", "CompleteChildQuest", "Destroy", "DestroyAllChild", "DestroyEntity", "DestroySelf", "DoCalculate", "EnableFunction", "EnableClientFunction",
			"FaceToPos", "FinishDoInteract", "FinishState", "FinishTalk", "GetItem", "DestroyQuestItem", "GuideTrigger", "CompleteGuide", "Invoke", "JumpTalk",
			"Log", "MoveToPos", "MoveWithSpline", "NewMoveWithSpline", "StopNewMoveWithSpline", "CharacterMoveToPoint", "PlayerMoveToPoint", "NpcMoveToPoint", "AssistCharacterMoveToPoint", "OpenSystemBoard",
			"OpenSystemFunction", "PlayCustomSequence", "PlayerLookAt", "EntityLookAt", "EntityTurnTo", "CharacterLookAt", "PlayFlow", "PlayMovie", "PlayEffect", "PlayEffect2",
			"RemoveEffect", "PlayMontage", "PlayRegisteredMontage", "PlaySequenceData", "PlayerInput", "Prompt", "AddPlayBubble", "PlayBubble", "ClearPlayBubble", "EnableAI",
			"RemoveFlowInteractOption", "SendNpcMail", "SetBehaviorIsPaused", "SetCameraMode", "SetEntityVisible", "SetEntityClientVisible", "SetEntityClientVisibleSave", "SetHeadIconVisible", "SetMoveSpeed", "SetNumberVar",
			"SetPlotMode", "SetPos", "SetVar", "SetActorVar", "ShowCenterText", "ShowMessage", "ShowTalk", "ModifySceneUiSubtitle", "SimpleMove", "SpawnChild",
			"SpawnEntity", "SyncVarToActorState", "Wait", "ModifyEntityDecoration", "AddBuffToEntity", "AddBuffToPlayer", "AddBuffToFollowShooter", "LockEntity", "UnlockEntity", "SetForceLock",
			"SetAreaState", "SetWuYinQuState", "RemoveBuffFromEntity", "RemoveBuffFromPlayer", "SetPlayerMoveControl", "UnlockTeleportTrigger", "ChangeTeamPosition", "ClientChangeTeamPosition", "ClaimLevelPlayReward", "ClaimDynamicEntityReward",
			"SetReviveRegion", "PromptQuestChapterUI", "FireBullet", "FireBulletEffect", "SetAssistCharacterPos", "SetPlayerPos", "ClientSetPlayerPos", "ClientPreEnableSubLevels", "ChangeSelfEntityState", "InterludeActions",
			"AddBuffToTriggeredEntity", "RemoveBuffToTriggeredEntity", "DetectTrigger", "ItemFoundationMatch", "SetBattleState", "WaitBattleCondition", "SendBattleTag", "UnlockSystemItem", "ClientUnlockAchievementSystemItem", "RunActions",
			"CommonTip", "EndCommonTip", "CommonTip2", "EnableNearbyTracking", "EnableLevelPlay", "UnLimitPlayerOperation", "LimitPlayerOperation", "SetPlayerOperationRestriction", "ClientSetPlayerOperationRestriction", "LeisureInteract",
			"NpcLeisureInteract", "ChangePhantom", "RestorePhantom", "TakePlotPhoto", "OpenQte", "Preload", "RemovePreloadResource", "ExecAlertSystemAction", "RecordDungeonEvent", "ResetLevelPlay",
			"SetAreaTimeState", "GetRewardByInteract", "WaitUntilLevelSequenceReachMark", "EnableKey4Func", "OpenQuickHackSystem", "GuestOperateUiAnimation", "VehicleEnter", "VehicleEnterNpc", "VehicleExitPlayer", "VehicleExitNpc",
			"VehicleTeleport", "ClientVehicleTeleport", "VehiclePlayPassengerVoice", "VehicleWaterfallClimbing", "TeleportToAndEnterVehicle", "VehicleMoveWithPathLine", "VehicleSprint", "VehicleSetSpeedImmediately", "TeleportDungeon", "SettlementDungeon",
			"ClaimDungeonReward", "ExitDungeon", "UnlockDungeonEntry", "FinishDungeon", "StopUiScreenEffect", "StartFlowTemplate", "BeginFlowTemplate", "ChangeFlowTemplate", "SetFlowTemplate", "EndFlowTemplate",
			"CloseFlowTemplate", "SendAiEvent", "FadeInScreen", "FadeOutScreen", "ChangeFightTeam", "ManualOccupations", "AddTrialCharacter", "UpdateTrialCharacter", "RestoreTrialCharacter", "RemoveTrialCharacter",
			"AddGuestCharacter", "RemoveGuestCharacter", "AddTrialFollowShooter", "RemoveTrialFollowShooter", "EnableFollowShooterAbility", "FollowShooterLeisureInteract", "ClientFollowShooterLeisureInteract", "DestroyQuest", "SetCameraAnim", "RotatorEntity",
			"TraceSpline", "ToggleScanSplineEffect", "ChangeTimer", "ToggleTimerPauseState", "EnableSystem", "PostAkEvent", "MoveSceneItem", "StopSceneItemMove", "ChangeLiftTarget", "HideByRangeInFlow",
			"ShowAllHidedGroupInFlow", "OpenSimpleGameplay", "ToggleRideFlyingCarUiGameplay", "ChangeActorTalker", "SwitchSubLevels", "SwitchDataLayers", "ActivateResetPoint", "TeleportToLatestResetPoint", "SetWeather", "SetTimeLockState",
			"SetWeatherLockState", "AdjustPlayerCamera", "AdjustPlayerCameraGravity", "RestorePlayerCameraAdjustment", "EnterMovieCamera", "ExitMovieCamera", "ResetPlayerCameraFocus", "UsePhantomSkill", "ChangePhantomFormation", "RestorePhantomFormation",
			"EnterOrbitalCamera", "ExitOrbitalCamera", "EnableSplineMoveModel", "SetSportsState", "PlayLevelSequence", "EnableTakePhotoClip", "SetExploreState", "EnableAoiNotify", "ChangeEntityPrefabPerformance", "ModifySceneItemAttributeTag",
			"ClientModifyTargetTag", "ToggleMapMarkState", "FocusOnMapMark", "ToggleHighlightExploreUi", "EnableTemporaryTeleport", "SetTeleControl", "ActiveAntiGravitySafePoint", "TriggerSpecificScanEffect", "SendClientEvent", "ClearFishingCabinInSaleItems",
			"AcceptFishingEntrust", "DestroyFishingBoat", "SlideRailStart", "SlideRailEnd", "SlidePerformStart", "BvbSendSystemEvent", "BvbSendAiEvent", "BvbPlayDialog", "BvbPlayerOperationConstraint", "BvbSkipChallenge",
			"SetSpineAnimation", "ChangeEntityCamp", "TrapDefenseChangeMiniMap", "TrapDefensePlayerOperationConstraint", "RogueGotoNextFloor", "RogueSelectRoom", "RogueActivatePortal", "RogueReceiveReward", "ExecRiskHarvestEffect", "MowingTowerGotoNextFloor",
			"SlashAndTowerGotoNextFloor", "RoleTowerGotoNextFloor", "DangoAbyssActivatePortal", "DangoAbyssGotoNextFloor", "DangoAbyssCreateRewardTreasureBox", "DangoAbyssReceiveReward", "RoverRogueRoomFinish", "RoverRogueActivate", "RoverRogueCreateRoomReward", "EnableActor",
			"ModifyActorMaterial", "SpecialOpModifyActorMaterialParamBySplineProgress", "ModifyActorMedia", "ToggleAirWall", "SetDataLayerTransitions", "TriggerCameraShake", "TriggerGamepadShake", "CreatePrefab", "DestroyPrefab", "ExecBattleAction",
			"ExecClientBattleAction", "RecoverDurability", "SetRegionConfig", "SetJigsawItem", "SetJigsawFoundation", "ResetEntity", "PlayDynamicSettlement", "SetInteractionLockState", "FinishCondition", "ClearEntityVisibleTag",
			"SetEntityPos", "ResetEntityPos", "ServerSetPlayerPos", "FixTeleControllerPos", "CustomJson", "FixFoundationRelation", "FixShowTargetRange", "TraceCurrentQuest", "ForceOccupations", "ServerForceEnableLevelPlay",
			"TeleportDungeonPos", "SetTimeScale", "FixGetItem", "SetAudioState", "PerformerAiSplineMove", "PerformerAiMoveTo", "EnterPatrolState", "PerformAiHideSelf", "ExecResurrection", "HideSpecificEntities",
			"ShowSpecificEntities", "HideTargetRange", "ShowTargetRange", "HideGroup", "ShowHidedGroup", "ReignsSetPropertyVisible", "ReignsChangeBackground", "ReignsChangePlayerName", "ReignsCallCard", "ReignsTriggerGuide",
			"ReignsAddBuff", "ReignsCheckSettle", "HonamiStoryInteractPickUp", "HonamiStoryReceiveCorruptedChestReward", "HonamiStoryActivateSafeEvacuation", "HonamiStoryGetItem", "HonamiStorySetFormation", "InfrActivityUpgradeInfrastructure", "SetNpcGroupPerform", "RemoveNpcGroupPerform",
			"EnableEntityLookAt", "DisableEntityLookAt", "OverrideAiBehaviorTree", "RestoreAiBehaviorTree", "FlowDefineNpcGroupPerform", "SeqEventAddTagToSelf", "SeqEventFireBullet", "SetMotorSpeed", "StartMotorCruise", "StopMotorCruise",
			"DriveMotorInSpecConfig", "MotorSoarInWindField", "CollectSunSpirit", "PerformSunSpiritGearRoundTrip", "TriggerDeadeyeMode", "OpenSystemBoardWithReturn", "ResumeSystemRewardPopup", "SummonEntity", "DestroySummonedEntities", "SetupMoraleSystem",
			"GiantToggleModel", "GiantTriggerResponse", "ActivateGiantTotalProgressNode", "RunActorCustomEvent", "RequestSystemFunction", "PlayWalkingOverlayMontage", "ChangeNpcAbpState", "CloseWalkingOverlayMontage", "SetSkillButtonEffect", "ScanEnrichmentArea",
			"TriggerSystemRandomPlot", "SetAudioEnable", "PhoneSystemInteract", "RollBlockGetReward", "EnterMovieMode", "ExitMovieMode", "StartRoadNetworkNavigation", "SetWayOccupancyState", "SendSceneActorsEvent", "ExecBpActorFunc",
			"ResetPlayerPosWithPresentation", "PlayerLookTowards", "DrinksRollRoleRequirement", "SetBlendAnim", "ReportTrackingEvent", "TetrisThrowBlock", "TetrisGameComplete", "TetrisTriggerDelayFall", "BossPilingRandomBuff", "BossPilingEnterNextInst",
			"DollGrabItemDelivery", "AvgPlayRoleAction", "AvgMoveRole", "AvgFocusRole", "AvgShakeUi", "DestroyDynamicEntities", "SheriffUnlockClue", "SheriffUnlockProgress", "SheriffChangeCriminalState", "SheriffChangeCriminalIdentity",
			"SheriffUnlockEnding", "SetSubScreenMode", "ClientSetSeasonState", "SeasonWeatherSetRotationLock", "SeasonWeatherChangeTo", "SeasonWeatherUnlockSpecial", "ToggleDragActorPlay", "SetTargetElementalAbility", "ToggleEntityElementalAbility", "CaptureElementalBox",
			"ChangeElementalBoxState", "SetElementalBoxToTarget", "DarkTideExecutePoisonCircle", "DarkTideSetMapMarkState", "DarkTideSwitchStage", "DarkTideInteractPickUp", "DarkTideRecoverHpPotion", "DarkTideRaiseHpPotionLimit", "DarkTideRefreshBuff", "DarkTideApplyRewardEffect",
			"DarkTideReceiveChestReward", "DarkTideCreateDropBox", "OverrideAbpAnimScheme", "HandBookModifySystemProgress", "ClientExecEntityPrefabAction", "LiveSetUi", "LiveSetDanmaku", "LiveSetParam", "LiveSetSc"
		};
	}
}
