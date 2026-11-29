using System;

namespace Aki.TDConfigMgr.Component;

public static class EConfigComponentExtensions
{
	public static string ToEnumString(this EConfigComponent value)
	{
		return value switch
		{
			EConfigComponent.AirWallSpawnerComponent => "AirWallSpawnerComponent", 
			EConfigComponent.ActorStateComponent => "ActorStateComponent", 
			EConfigComponent.BehaviorFlowComponent => "BehaviorFlowComponent", 
			EConfigComponent.CalculateComponent => "CalculateComponent", 
			EConfigComponent.EntitySpawnerComponent => "EntitySpawnerComponent", 
			EConfigComponent.EventComponent => "EventComponent", 
			EConfigComponent.FlowComponent => "FlowComponent", 
			EConfigComponent.GrabComponent => "GrabComponent", 
			EConfigComponent.InteractiveComponent => "InteractiveComponent", 
			EConfigComponent.LampComponent => "LampComponent", 
			EConfigComponent.MoveComponent => "MoveComponent", 
			EConfigComponent.NpcComponent => "NpcComponent", 
			EConfigComponent.RefreshEntityComponent => "RefreshEntityComponent", 
			EConfigComponent.RefreshSingleComponent => "RefreshSingleComponent", 
			EConfigComponent.RotatorComponent => "RotatorComponent", 
			EConfigComponent.RotatorComponent2 => "RotatorComponent2", 
			EConfigComponent.RoleMotionInteractComponent => "RoleMotionInteractComponent", 
			EConfigComponent.SimpleComponent => "SimpleComponent", 
			EConfigComponent.SphereComponent => "SphereComponent", 
			EConfigComponent.SphereFactoryComponent => "SphereFactoryComponent", 
			EConfigComponent.SpringBoardComponent => "SpringBoardComponent", 
			EConfigComponent.SpringComponent => "SpringComponent", 
			EConfigComponent.StateComponent => "StateComponent", 
			EConfigComponent.SwitcherComponent => "SwitcherComponent", 
			EConfigComponent.SpawnMonsterComponent => "SpawnMonsterComponent", 
			EConfigComponent.TalkComponent => "TalkComponent", 
			EConfigComponent.TrampleUe5Component => "TrampleUe5Component", 
			EConfigComponent.TriggerComponent => "TriggerComponent", 
			EConfigComponent.ClientTriggerComponent => "ClientTriggerComponent", 
			EConfigComponent.TriggerUe5Component => "TriggerUe5Component", 
			EConfigComponent.UndergroundComponent => "UndergroundComponent", 
			EConfigComponent.InteractComponent => "InteractComponent", 
			EConfigComponent.VarComponent => "VarComponent", 
			EConfigComponent.AiComponent => "AiComponent", 
			EConfigComponent.LevelAiComponent => "LevelAiComponent", 
			EConfigComponent.AttributeComponent => "AttributeComponent", 
			EConfigComponent.BaseInfoComponent => "BaseInfoComponent", 
			EConfigComponent.RewardComponent => "RewardComponent", 
			EConfigComponent.RefreshComponent => "RefreshComponent", 
			EConfigComponent.RefreshGroupComponent => "RefreshGroupComponent", 
			EConfigComponent.TreasureBoxComponent => "TreasureBoxComponent", 
			EConfigComponent.EntityStateComponent => "EntityStateComponent", 
			EConfigComponent.SceneItemAttributeComponent => "SceneItemAttributeComponent", 
			EConfigComponent.HookLockPoint => "HookLockPoint", 
			EConfigComponent.HookFetchComponent => "HookFetchComponent", 
			EConfigComponent.TargetGearComponent => "TargetGearComponent", 
			EConfigComponent.TargetGearGroupComponent => "TargetGearGroupComponent", 
			EConfigComponent.ItemFoundation => "ItemFoundation", 
			EConfigComponent.ItemFoundation2 => "ItemFoundation2", 
			EConfigComponent.PullingObjectFoundation => "PullingObjectFoundation", 
			EConfigComponent.JigsawItem => "JigsawItem", 
			EConfigComponent.JigsawFoundation => "JigsawFoundation", 
			EConfigComponent.CollectComponent => "CollectComponent", 
			EConfigComponent.TeleControl2 => "TeleControl2", 
			EConfigComponent.DestructibleItem => "DestructibleItem", 
			EConfigComponent.LevelPlayComponent => "LevelPlayComponent", 
			EConfigComponent.VisionComponent => "VisionComponent", 
			EConfigComponent.VisionCaptureComponent => "VisionCaptureComponent", 
			EConfigComponent.EntityGroupComponent => "EntityGroupComponent", 
			EConfigComponent.ResetEntitiesPosComponent => "ResetEntitiesPosComponent", 
			EConfigComponent.ResetSelfPosComponent => "ResetSelfPosComponent", 
			EConfigComponent.AdsorbComponent => "AdsorbComponent", 
			EConfigComponent.TeleportComponent => "TeleportComponent", 
			EConfigComponent.TrampleComponent => "TrampleComponent", 
			EConfigComponent.NpcPerformComponent => "NpcPerformComponent", 
			EConfigComponent.InteractGearComponent => "InteractGearComponent", 
			EConfigComponent.LiftComponent => "LiftComponent", 
			EConfigComponent.FollowTrackComponent => "FollowTrackComponent", 
			EConfigComponent.SceneItemLifeCycleComponent => "SceneItemLifeCycleComponent", 
			EConfigComponent.BubbleComponent => "BubbleComponent", 
			EConfigComponent.FightInteractComponent => "FightInteractComponent", 
			EConfigComponent.NearbyTrackingComponent => "NearbyTrackingComponent", 
			EConfigComponent.EntityPackageComponent => "EntityPackageComponent", 
			EConfigComponent.SkyboxComponent => "SkyboxComponent", 
			EConfigComponent.StateHintComponent => "StateHintComponent", 
			EConfigComponent.EntityVisibleComponent => "EntityVisibleComponent", 
			EConfigComponent.CombinedVisibleGroupComponent => "CombinedVisibleGroupComponent", 
			EConfigComponent.WeaponComponent => "WeaponComponent", 
			EConfigComponent.DungeonEntryComponent => "DungeonEntryComponent", 
			EConfigComponent.ResurrectionComponent => "ResurrectionComponent", 
			EConfigComponent.BuffProducerComponent => "BuffProducerComponent", 
			EConfigComponent.BuffConsumerComponent => "BuffConsumerComponent", 
			EConfigComponent.GuideLineCreatorComponent => "GuideLineCreatorComponent", 
			EConfigComponent.InteractAudioComponent => "InteractAudioComponent", 
			EConfigComponent.DropComponent => "DropComponent", 
			EConfigComponent.AdviseItemComponent => "AdviseItemComponent", 
			EConfigComponent.VisionItemComponent => "VisionItemComponent", 
			EConfigComponent.MonsterComponent => "MonsterComponent", 
			EConfigComponent.CombatComponent => "CombatComponent", 
			EConfigComponent.EntityListComponent => "EntityListComponent", 
			EConfigComponent.AnimalComponent => "AnimalComponent", 
			EConfigComponent.EntityAudioComponent => "EntityAudioComponent", 
			EConfigComponent.EntityStateAudioComponent => "EntityStateAudioComponent", 
			EConfigComponent.EntityCustomAudioComponent => "EntityCustomAudioComponent", 
			EConfigComponent.SceneItemMovementComponent => "SceneItemMovementComponent", 
			EConfigComponent.RangeComponent => "RangeComponent", 
			EConfigComponent.ExtraRangeComponent => "ExtraRangeComponent", 
			EConfigComponent.TimelineTrackControlComponent => "TimelineTrackControlComponent", 
			EConfigComponent.SplineComponent => "SplineComponent", 
			EConfigComponent.SceneActorRefComponent => "SceneActorRefComponent", 
			EConfigComponent.EditCustomAoiComponent => "EditCustomAoiComponent", 
			EConfigComponent.SceneBulletComponent => "SceneBulletComponent", 
			EConfigComponent.TurntableControlComponent => "TurntableControlComponent", 
			EConfigComponent.ConditionListenerComponent => "ConditionListenerComponent", 
			EConfigComponent.AttachTargetComponent => "AttachTargetComponent", 
			EConfigComponent.ReboundComponent => "ReboundComponent", 
			EConfigComponent.LevitateMagnetComponent => "LevitateMagnetComponent", 
			EConfigComponent.PhotoTargetComponent => "PhotoTargetComponent", 
			EConfigComponent.AiAlertNotifyComponent => "AiAlertNotifyComponent", 
			EConfigComponent.MonsterGachaItemComponent => "MonsterGachaItemComponent", 
			EConfigComponent.MonsterGachaBaseComponent => "MonsterGachaBaseComponent", 
			EConfigComponent.ProgressBarControlComponent => "ProgressBarControlComponent", 
			EConfigComponent.ConveyorBeltComponent => "ConveyorBeltComponent", 
			EConfigComponent.DynamicTeleportComponent => "DynamicTeleportComponent", 
			EConfigComponent.ExploreSkillInteractComponent => "ExploreSkillInteractComponent", 
			EConfigComponent.ExploreSkillInteractGroupComponent => "ExploreSkillInteractGroupComponent", 
			EConfigComponent.FanComponent => "FanComponent", 
			EConfigComponent.PasserbyNpcSpawnComponent => "PasserbyNpcSpawnComponent", 
			EConfigComponent.ModelComponent => "ModelComponent", 
			EConfigComponent.EntityBundleComponent => "EntityBundleComponent", 
			EConfigComponent.BeamCastComponent => "BeamCastComponent", 
			EConfigComponent.BeamReceiveComponent => "BeamReceiveComponent", 
			EConfigComponent.TimeStopComponent => "TimeStopComponent", 
			EConfigComponent.PortalComponent => "PortalComponent", 
			EConfigComponent.NoRenderPortalComponent => "NoRenderPortalComponent", 
			EConfigComponent.EffectAreaComponent => "EffectAreaComponent", 
			EConfigComponent.PhysicsConstraintComponent => "PhysicsConstraintComponent", 
			EConfigComponent.FollowDecorationComponent => "FollowDecorationComponent", 
			EConfigComponent.FollowShooterComponent => "FollowShooterComponent", 
			EConfigComponent.ConnectorComponent => "ConnectorComponent", 
			EConfigComponent.CharacterConnectorComponent => "CharacterConnectorComponent", 
			EConfigComponent.HitComponent => "HitComponent", 
			EConfigComponent.DynamicPortalCreatorComponent => "DynamicPortalCreatorComponent", 
			EConfigComponent.AiGearStrategyComponent => "AiGearStrategyComponent", 
			EConfigComponent.PickInteractComponent => "PickInteractComponent", 
			EConfigComponent.LocationSafetyComponent => "LocationSafetyComponent", 
			EConfigComponent.BatchBulletCasterComponent => "BatchBulletCasterComponent", 
			EConfigComponent.VehicleComponent => "VehicleComponent", 
			EConfigComponent.EnrichmentAreaComponent => "EnrichmentAreaComponent", 
			EConfigComponent.ChessmanComponent => "ChessmanComponent", 
			EConfigComponent.MonitorComponent => "MonitorComponent", 
			EConfigComponent.GroupAiComponent => "GroupAiComponent", 
			EConfigComponent.InhalationAbilityComponent => "InhalationAbilityComponent", 
			EConfigComponent.InhaledItemComponent => "InhaledItemComponent", 
			EConfigComponent.AirPassageComponent => "AirPassageComponent", 
			EConfigComponent.RenderSpecifiedRangeComponent => "RenderSpecifiedRangeComponent", 
			EConfigComponent.LevelPrefabPerformComponent => "LevelPrefabPerformComponent", 
			EConfigComponent.SceneItemAiComponent => "SceneItemAiComponent", 
			EConfigComponent.GravityFlipComponent => "GravityFlipComponent", 
			EConfigComponent.LevelSequenceFrameEventComponent => "LevelSequenceFrameEventComponent", 
			EConfigComponent.LevelQteComponent => "LevelQteComponent", 
			EConfigComponent.WalkingPatternComponent => "WalkingPatternComponent", 
			EConfigComponent.LifePointCenterComponent => "LifePointCenterComponent", 
			EConfigComponent.HackManagementComponent => "HackManagementComponent", 
			EConfigComponent.ClientConditionListenerComponent => "ClientConditionListenerComponent", 
			EConfigComponent.TemplateEntitySpawnerComponent => "TemplateEntitySpawnerComponent", 
			EConfigComponent.WindSourceComponent => "WindSourceComponent", 
			EConfigComponent.SlideRailComponent => "SlideRailComponent", 
			EConfigComponent.CurveControlComponent => "CurveControlComponent", 
			EConfigComponent.EntityBatchRefreshComponent => "EntityBatchRefreshComponent", 
			EConfigComponent.SimpleCombatComponent => "SimpleCombatComponent", 
			EConfigComponent.GridObjectComponent => "GridObjectComponent", 
			EConfigComponent.GodKingFrequencyControllerComponent => "GodKingFrequencyControllerComponent", 
			EConfigComponent.PerformanceOptimizationComponent => "PerformanceOptimizationComponent", 
			EConfigComponent.SceneItemEventListenerComponent => "SceneItemEventListenerComponent", 
			EConfigComponent.DynamicSpawnMonsterPointComponent => "DynamicSpawnMonsterPointComponent", 
			EConfigComponent.DynamicSpawnMonsterComponent => "DynamicSpawnMonsterComponent", 
			EConfigComponent.RollBlockComponent => "RollBlockComponent", 
			EConfigComponent.RollBlockFloorComponent => "RollBlockFloorComponent", 
			EConfigComponent.RollBlockItemComponent => "RollBlockItemComponent", 
			EConfigComponent.SunSpiritCollectComponent => "SunSpiritCollectComponent", 
			EConfigComponent.SunSpiritLauncherComponent => "SunSpiritLauncherComponent", 
			EConfigComponent.SunSpiritGearComponent => "SunSpiritGearComponent", 
			EConfigComponent.MotorSlideComponent => "MotorSlideComponent", 
			EConfigComponent.ProceduralVisualComponent => "ProceduralVisualComponent", 
			EConfigComponent.RoadNetworkNavigationComponent => "RoadNetworkNavigationComponent", 
			EConfigComponent.DynamicEntityRewardComponent => "DynamicEntityRewardComponent", 
			EConfigComponent.FurnitureSlotComponent => "FurnitureSlotComponent", 
			EConfigComponent.VisionDisplayComponent => "VisionDisplayComponent", 
			EConfigComponent.SystemModuleDataSyncComponent => "SystemModuleDataSyncComponent", 
			EConfigComponent.ExhibitComponent => "ExhibitComponent", 
			EConfigComponent.SlidePerformComponent => "SlidePerformComponent", 
			EConfigComponent.TimeScheduleComponent => "TimeScheduleComponent", 
			EConfigComponent.ProjectorComponent => "ProjectorComponent", 
			EConfigComponent.ProceduralMaterialComponent => "ProceduralMaterialComponent", 
			EConfigComponent.GameplayDataPersistenceComponent => "GameplayDataPersistenceComponent", 
			EConfigComponent.FlowerPollutionComponent => "FlowerPollutionComponent", 
			EConfigComponent.QuickHackComponent => "QuickHackComponent", 
			EConfigComponent.DollGrabMachineComponent => "DollGrabMachineComponent", 
			EConfigComponent.DollGrabShowcaseComponent => "DollGrabShowcaseComponent", 
			EConfigComponent.WuWaGoComponent => "WuWaGoComponent", 
			EConfigComponent.DragActorPlayComponent => "DragActorPlayComponent", 
			EConfigComponent.PathDrivenActorSpawnerComponent => "PathDrivenActorSpawnerComponent", 
			EConfigComponent.ElementalHolderComponent => "ElementalHolderComponent", 
			EConfigComponent.ElementalEffectComponent => "ElementalEffectComponent", 
			EConfigComponent.IndependentSystemRewardComponent => "IndependentSystemRewardComponent", 
			EConfigComponent.Graph3dComponent => "Graph3dComponent", 
			EConfigComponent.Graph3dEffectComponent => "Graph3dEffectComponent", 
			EConfigComponent.ElementalBoxFoundationComponent => "ElementalBoxFoundationComponent", 
			EConfigComponent.ElementalWellComponent => "ElementalWellComponent", 
			EConfigComponent.StreamingSourceTriggerPointComponent => "StreamingSourceTriggerPointComponent", 
			EConfigComponent.NoiseRemovalComponent => "NoiseRemovalComponent", 
			EConfigComponent.SceneTextComponent => "SceneTextComponent", 
			EConfigComponent.NavMeshComponent => "NavMeshComponent", 
			EConfigComponent.DynamicLevelPlayRandomPointComponent => "DynamicLevelPlayRandomPointComponent", 
			EConfigComponent.DynamicLevelPlayComponent => "DynamicLevelPlayComponent", 
			EConfigComponent.FrequencyPaintComponent => "FrequencyPaintComponent", 
			EConfigComponent.TurntableConnectorComponent => "TurntableConnectorComponent", 
			_ => value.ToString(), 
		};
	}

	public static EConfigComponent FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EConfigComponent 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EConfigComponent value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EConfigComponent.AirWallSpawnerComponent;
			return false;
		}
		switch (name)
		{
		case "AirWallSpawnerComponent":
			value = EConfigComponent.AirWallSpawnerComponent;
			return true;
		case "ActorStateComponent":
			value = EConfigComponent.ActorStateComponent;
			return true;
		case "BehaviorFlowComponent":
			value = EConfigComponent.BehaviorFlowComponent;
			return true;
		case "CalculateComponent":
			value = EConfigComponent.CalculateComponent;
			return true;
		case "EntitySpawnerComponent":
			value = EConfigComponent.EntitySpawnerComponent;
			return true;
		case "EventComponent":
			value = EConfigComponent.EventComponent;
			return true;
		case "FlowComponent":
			value = EConfigComponent.FlowComponent;
			return true;
		case "GrabComponent":
			value = EConfigComponent.GrabComponent;
			return true;
		case "InteractiveComponent":
			value = EConfigComponent.InteractiveComponent;
			return true;
		case "LampComponent":
			value = EConfigComponent.LampComponent;
			return true;
		case "MoveComponent":
			value = EConfigComponent.MoveComponent;
			return true;
		case "NpcComponent":
			value = EConfigComponent.NpcComponent;
			return true;
		case "RefreshEntityComponent":
			value = EConfigComponent.RefreshEntityComponent;
			return true;
		case "RefreshSingleComponent":
			value = EConfigComponent.RefreshSingleComponent;
			return true;
		case "RotatorComponent":
			value = EConfigComponent.RotatorComponent;
			return true;
		case "RotatorComponent2":
			value = EConfigComponent.RotatorComponent2;
			return true;
		case "RoleMotionInteractComponent":
			value = EConfigComponent.RoleMotionInteractComponent;
			return true;
		case "SimpleComponent":
			value = EConfigComponent.SimpleComponent;
			return true;
		case "SphereComponent":
			value = EConfigComponent.SphereComponent;
			return true;
		case "SphereFactoryComponent":
			value = EConfigComponent.SphereFactoryComponent;
			return true;
		case "SpringBoardComponent":
			value = EConfigComponent.SpringBoardComponent;
			return true;
		case "SpringComponent":
			value = EConfigComponent.SpringComponent;
			return true;
		case "StateComponent":
			value = EConfigComponent.StateComponent;
			return true;
		case "SwitcherComponent":
			value = EConfigComponent.SwitcherComponent;
			return true;
		case "SpawnMonsterComponent":
			value = EConfigComponent.SpawnMonsterComponent;
			return true;
		case "TalkComponent":
			value = EConfigComponent.TalkComponent;
			return true;
		case "TrampleUe5Component":
			value = EConfigComponent.TrampleUe5Component;
			return true;
		case "TriggerComponent":
			value = EConfigComponent.TriggerComponent;
			return true;
		case "ClientTriggerComponent":
			value = EConfigComponent.ClientTriggerComponent;
			return true;
		case "TriggerUe5Component":
			value = EConfigComponent.TriggerUe5Component;
			return true;
		case "UndergroundComponent":
			value = EConfigComponent.UndergroundComponent;
			return true;
		case "InteractComponent":
			value = EConfigComponent.InteractComponent;
			return true;
		case "VarComponent":
			value = EConfigComponent.VarComponent;
			return true;
		case "AiComponent":
			value = EConfigComponent.AiComponent;
			return true;
		case "LevelAiComponent":
			value = EConfigComponent.LevelAiComponent;
			return true;
		case "AttributeComponent":
			value = EConfigComponent.AttributeComponent;
			return true;
		case "BaseInfoComponent":
			value = EConfigComponent.BaseInfoComponent;
			return true;
		case "RewardComponent":
			value = EConfigComponent.RewardComponent;
			return true;
		case "RefreshComponent":
			value = EConfigComponent.RefreshComponent;
			return true;
		case "RefreshGroupComponent":
			value = EConfigComponent.RefreshGroupComponent;
			return true;
		case "TreasureBoxComponent":
			value = EConfigComponent.TreasureBoxComponent;
			return true;
		case "EntityStateComponent":
			value = EConfigComponent.EntityStateComponent;
			return true;
		case "SceneItemAttributeComponent":
			value = EConfigComponent.SceneItemAttributeComponent;
			return true;
		case "HookLockPoint":
			value = EConfigComponent.HookLockPoint;
			return true;
		case "HookFetchComponent":
			value = EConfigComponent.HookFetchComponent;
			return true;
		case "TargetGearComponent":
			value = EConfigComponent.TargetGearComponent;
			return true;
		case "TargetGearGroupComponent":
			value = EConfigComponent.TargetGearGroupComponent;
			return true;
		case "ItemFoundation":
			value = EConfigComponent.ItemFoundation;
			return true;
		case "ItemFoundation2":
			value = EConfigComponent.ItemFoundation2;
			return true;
		case "PullingObjectFoundation":
			value = EConfigComponent.PullingObjectFoundation;
			return true;
		case "JigsawItem":
			value = EConfigComponent.JigsawItem;
			return true;
		case "JigsawFoundation":
			value = EConfigComponent.JigsawFoundation;
			return true;
		case "CollectComponent":
			value = EConfigComponent.CollectComponent;
			return true;
		case "TeleControl2":
			value = EConfigComponent.TeleControl2;
			return true;
		case "DestructibleItem":
			value = EConfigComponent.DestructibleItem;
			return true;
		case "LevelPlayComponent":
			value = EConfigComponent.LevelPlayComponent;
			return true;
		case "VisionComponent":
			value = EConfigComponent.VisionComponent;
			return true;
		case "VisionCaptureComponent":
			value = EConfigComponent.VisionCaptureComponent;
			return true;
		case "EntityGroupComponent":
			value = EConfigComponent.EntityGroupComponent;
			return true;
		case "ResetEntitiesPosComponent":
			value = EConfigComponent.ResetEntitiesPosComponent;
			return true;
		case "ResetSelfPosComponent":
			value = EConfigComponent.ResetSelfPosComponent;
			return true;
		case "AdsorbComponent":
			value = EConfigComponent.AdsorbComponent;
			return true;
		case "TeleportComponent":
			value = EConfigComponent.TeleportComponent;
			return true;
		case "TrampleComponent":
			value = EConfigComponent.TrampleComponent;
			return true;
		case "NpcPerformComponent":
			value = EConfigComponent.NpcPerformComponent;
			return true;
		case "InteractGearComponent":
			value = EConfigComponent.InteractGearComponent;
			return true;
		case "LiftComponent":
			value = EConfigComponent.LiftComponent;
			return true;
		case "FollowTrackComponent":
			value = EConfigComponent.FollowTrackComponent;
			return true;
		case "SceneItemLifeCycleComponent":
			value = EConfigComponent.SceneItemLifeCycleComponent;
			return true;
		case "BubbleComponent":
			value = EConfigComponent.BubbleComponent;
			return true;
		case "FightInteractComponent":
			value = EConfigComponent.FightInteractComponent;
			return true;
		case "NearbyTrackingComponent":
			value = EConfigComponent.NearbyTrackingComponent;
			return true;
		case "EntityPackageComponent":
			value = EConfigComponent.EntityPackageComponent;
			return true;
		case "SkyboxComponent":
			value = EConfigComponent.SkyboxComponent;
			return true;
		case "StateHintComponent":
			value = EConfigComponent.StateHintComponent;
			return true;
		case "EntityVisibleComponent":
			value = EConfigComponent.EntityVisibleComponent;
			return true;
		case "CombinedVisibleGroupComponent":
			value = EConfigComponent.CombinedVisibleGroupComponent;
			return true;
		case "WeaponComponent":
			value = EConfigComponent.WeaponComponent;
			return true;
		case "DungeonEntryComponent":
			value = EConfigComponent.DungeonEntryComponent;
			return true;
		case "ResurrectionComponent":
			value = EConfigComponent.ResurrectionComponent;
			return true;
		case "BuffProducerComponent":
			value = EConfigComponent.BuffProducerComponent;
			return true;
		case "BuffConsumerComponent":
			value = EConfigComponent.BuffConsumerComponent;
			return true;
		case "GuideLineCreatorComponent":
			value = EConfigComponent.GuideLineCreatorComponent;
			return true;
		case "InteractAudioComponent":
			value = EConfigComponent.InteractAudioComponent;
			return true;
		case "DropComponent":
			value = EConfigComponent.DropComponent;
			return true;
		case "AdviseItemComponent":
			value = EConfigComponent.AdviseItemComponent;
			return true;
		case "VisionItemComponent":
			value = EConfigComponent.VisionItemComponent;
			return true;
		case "MonsterComponent":
			value = EConfigComponent.MonsterComponent;
			return true;
		case "CombatComponent":
			value = EConfigComponent.CombatComponent;
			return true;
		case "EntityListComponent":
			value = EConfigComponent.EntityListComponent;
			return true;
		case "AnimalComponent":
			value = EConfigComponent.AnimalComponent;
			return true;
		case "EntityAudioComponent":
			value = EConfigComponent.EntityAudioComponent;
			return true;
		case "EntityStateAudioComponent":
			value = EConfigComponent.EntityStateAudioComponent;
			return true;
		case "EntityCustomAudioComponent":
			value = EConfigComponent.EntityCustomAudioComponent;
			return true;
		case "SceneItemMovementComponent":
			value = EConfigComponent.SceneItemMovementComponent;
			return true;
		case "RangeComponent":
			value = EConfigComponent.RangeComponent;
			return true;
		case "ExtraRangeComponent":
			value = EConfigComponent.ExtraRangeComponent;
			return true;
		case "TimelineTrackControlComponent":
			value = EConfigComponent.TimelineTrackControlComponent;
			return true;
		case "SplineComponent":
			value = EConfigComponent.SplineComponent;
			return true;
		case "SceneActorRefComponent":
			value = EConfigComponent.SceneActorRefComponent;
			return true;
		case "EditCustomAoiComponent":
			value = EConfigComponent.EditCustomAoiComponent;
			return true;
		case "SceneBulletComponent":
			value = EConfigComponent.SceneBulletComponent;
			return true;
		case "TurntableControlComponent":
			value = EConfigComponent.TurntableControlComponent;
			return true;
		case "ConditionListenerComponent":
			value = EConfigComponent.ConditionListenerComponent;
			return true;
		case "AttachTargetComponent":
			value = EConfigComponent.AttachTargetComponent;
			return true;
		case "ReboundComponent":
			value = EConfigComponent.ReboundComponent;
			return true;
		case "LevitateMagnetComponent":
			value = EConfigComponent.LevitateMagnetComponent;
			return true;
		case "PhotoTargetComponent":
			value = EConfigComponent.PhotoTargetComponent;
			return true;
		case "AiAlertNotifyComponent":
			value = EConfigComponent.AiAlertNotifyComponent;
			return true;
		case "MonsterGachaItemComponent":
			value = EConfigComponent.MonsterGachaItemComponent;
			return true;
		case "MonsterGachaBaseComponent":
			value = EConfigComponent.MonsterGachaBaseComponent;
			return true;
		case "ProgressBarControlComponent":
			value = EConfigComponent.ProgressBarControlComponent;
			return true;
		case "ConveyorBeltComponent":
			value = EConfigComponent.ConveyorBeltComponent;
			return true;
		case "DynamicTeleportComponent":
			value = EConfigComponent.DynamicTeleportComponent;
			return true;
		case "ExploreSkillInteractComponent":
			value = EConfigComponent.ExploreSkillInteractComponent;
			return true;
		case "ExploreSkillInteractGroupComponent":
			value = EConfigComponent.ExploreSkillInteractGroupComponent;
			return true;
		case "FanComponent":
			value = EConfigComponent.FanComponent;
			return true;
		case "PasserbyNpcSpawnComponent":
			value = EConfigComponent.PasserbyNpcSpawnComponent;
			return true;
		case "ModelComponent":
			value = EConfigComponent.ModelComponent;
			return true;
		case "EntityBundleComponent":
			value = EConfigComponent.EntityBundleComponent;
			return true;
		case "BeamCastComponent":
			value = EConfigComponent.BeamCastComponent;
			return true;
		case "BeamReceiveComponent":
			value = EConfigComponent.BeamReceiveComponent;
			return true;
		case "TimeStopComponent":
			value = EConfigComponent.TimeStopComponent;
			return true;
		case "PortalComponent":
			value = EConfigComponent.PortalComponent;
			return true;
		case "NoRenderPortalComponent":
			value = EConfigComponent.NoRenderPortalComponent;
			return true;
		case "EffectAreaComponent":
			value = EConfigComponent.EffectAreaComponent;
			return true;
		case "PhysicsConstraintComponent":
			value = EConfigComponent.PhysicsConstraintComponent;
			return true;
		case "FollowDecorationComponent":
			value = EConfigComponent.FollowDecorationComponent;
			return true;
		case "FollowShooterComponent":
			value = EConfigComponent.FollowShooterComponent;
			return true;
		case "ConnectorComponent":
			value = EConfigComponent.ConnectorComponent;
			return true;
		case "CharacterConnectorComponent":
			value = EConfigComponent.CharacterConnectorComponent;
			return true;
		case "HitComponent":
			value = EConfigComponent.HitComponent;
			return true;
		case "DynamicPortalCreatorComponent":
			value = EConfigComponent.DynamicPortalCreatorComponent;
			return true;
		case "AiGearStrategyComponent":
			value = EConfigComponent.AiGearStrategyComponent;
			return true;
		case "PickInteractComponent":
			value = EConfigComponent.PickInteractComponent;
			return true;
		case "LocationSafetyComponent":
			value = EConfigComponent.LocationSafetyComponent;
			return true;
		case "BatchBulletCasterComponent":
			value = EConfigComponent.BatchBulletCasterComponent;
			return true;
		case "VehicleComponent":
			value = EConfigComponent.VehicleComponent;
			return true;
		case "EnrichmentAreaComponent":
			value = EConfigComponent.EnrichmentAreaComponent;
			return true;
		case "ChessmanComponent":
			value = EConfigComponent.ChessmanComponent;
			return true;
		case "MonitorComponent":
			value = EConfigComponent.MonitorComponent;
			return true;
		case "GroupAiComponent":
			value = EConfigComponent.GroupAiComponent;
			return true;
		case "InhalationAbilityComponent":
			value = EConfigComponent.InhalationAbilityComponent;
			return true;
		case "InhaledItemComponent":
			value = EConfigComponent.InhaledItemComponent;
			return true;
		case "AirPassageComponent":
			value = EConfigComponent.AirPassageComponent;
			return true;
		case "RenderSpecifiedRangeComponent":
			value = EConfigComponent.RenderSpecifiedRangeComponent;
			return true;
		case "LevelPrefabPerformComponent":
			value = EConfigComponent.LevelPrefabPerformComponent;
			return true;
		case "SceneItemAiComponent":
			value = EConfigComponent.SceneItemAiComponent;
			return true;
		case "GravityFlipComponent":
			value = EConfigComponent.GravityFlipComponent;
			return true;
		case "LevelSequenceFrameEventComponent":
			value = EConfigComponent.LevelSequenceFrameEventComponent;
			return true;
		case "LevelQteComponent":
			value = EConfigComponent.LevelQteComponent;
			return true;
		case "WalkingPatternComponent":
			value = EConfigComponent.WalkingPatternComponent;
			return true;
		case "LifePointCenterComponent":
			value = EConfigComponent.LifePointCenterComponent;
			return true;
		case "HackManagementComponent":
			value = EConfigComponent.HackManagementComponent;
			return true;
		case "ClientConditionListenerComponent":
			value = EConfigComponent.ClientConditionListenerComponent;
			return true;
		case "TemplateEntitySpawnerComponent":
			value = EConfigComponent.TemplateEntitySpawnerComponent;
			return true;
		case "WindSourceComponent":
			value = EConfigComponent.WindSourceComponent;
			return true;
		case "SlideRailComponent":
			value = EConfigComponent.SlideRailComponent;
			return true;
		case "CurveControlComponent":
			value = EConfigComponent.CurveControlComponent;
			return true;
		case "EntityBatchRefreshComponent":
			value = EConfigComponent.EntityBatchRefreshComponent;
			return true;
		case "SimpleCombatComponent":
			value = EConfigComponent.SimpleCombatComponent;
			return true;
		case "GridObjectComponent":
			value = EConfigComponent.GridObjectComponent;
			return true;
		case "GodKingFrequencyControllerComponent":
			value = EConfigComponent.GodKingFrequencyControllerComponent;
			return true;
		case "PerformanceOptimizationComponent":
			value = EConfigComponent.PerformanceOptimizationComponent;
			return true;
		case "SceneItemEventListenerComponent":
			value = EConfigComponent.SceneItemEventListenerComponent;
			return true;
		case "DynamicSpawnMonsterPointComponent":
			value = EConfigComponent.DynamicSpawnMonsterPointComponent;
			return true;
		case "DynamicSpawnMonsterComponent":
			value = EConfigComponent.DynamicSpawnMonsterComponent;
			return true;
		case "RollBlockComponent":
			value = EConfigComponent.RollBlockComponent;
			return true;
		case "RollBlockFloorComponent":
			value = EConfigComponent.RollBlockFloorComponent;
			return true;
		case "RollBlockItemComponent":
			value = EConfigComponent.RollBlockItemComponent;
			return true;
		case "SunSpiritCollectComponent":
			value = EConfigComponent.SunSpiritCollectComponent;
			return true;
		case "SunSpiritLauncherComponent":
			value = EConfigComponent.SunSpiritLauncherComponent;
			return true;
		case "SunSpiritGearComponent":
			value = EConfigComponent.SunSpiritGearComponent;
			return true;
		case "MotorSlideComponent":
			value = EConfigComponent.MotorSlideComponent;
			return true;
		case "ProceduralVisualComponent":
			value = EConfigComponent.ProceduralVisualComponent;
			return true;
		case "RoadNetworkNavigationComponent":
			value = EConfigComponent.RoadNetworkNavigationComponent;
			return true;
		case "DynamicEntityRewardComponent":
			value = EConfigComponent.DynamicEntityRewardComponent;
			return true;
		case "FurnitureSlotComponent":
			value = EConfigComponent.FurnitureSlotComponent;
			return true;
		case "VisionDisplayComponent":
			value = EConfigComponent.VisionDisplayComponent;
			return true;
		case "SystemModuleDataSyncComponent":
			value = EConfigComponent.SystemModuleDataSyncComponent;
			return true;
		case "ExhibitComponent":
			value = EConfigComponent.ExhibitComponent;
			return true;
		case "SlidePerformComponent":
			value = EConfigComponent.SlidePerformComponent;
			return true;
		case "TimeScheduleComponent":
			value = EConfigComponent.TimeScheduleComponent;
			return true;
		case "ProjectorComponent":
			value = EConfigComponent.ProjectorComponent;
			return true;
		case "ProceduralMaterialComponent":
			value = EConfigComponent.ProceduralMaterialComponent;
			return true;
		case "GameplayDataPersistenceComponent":
			value = EConfigComponent.GameplayDataPersistenceComponent;
			return true;
		case "FlowerPollutionComponent":
			value = EConfigComponent.FlowerPollutionComponent;
			return true;
		case "QuickHackComponent":
			value = EConfigComponent.QuickHackComponent;
			return true;
		case "DollGrabMachineComponent":
			value = EConfigComponent.DollGrabMachineComponent;
			return true;
		case "DollGrabShowcaseComponent":
			value = EConfigComponent.DollGrabShowcaseComponent;
			return true;
		case "WuWaGoComponent":
			value = EConfigComponent.WuWaGoComponent;
			return true;
		case "DragActorPlayComponent":
			value = EConfigComponent.DragActorPlayComponent;
			return true;
		case "PathDrivenActorSpawnerComponent":
			value = EConfigComponent.PathDrivenActorSpawnerComponent;
			return true;
		case "ElementalHolderComponent":
			value = EConfigComponent.ElementalHolderComponent;
			return true;
		case "ElementalEffectComponent":
			value = EConfigComponent.ElementalEffectComponent;
			return true;
		case "IndependentSystemRewardComponent":
			value = EConfigComponent.IndependentSystemRewardComponent;
			return true;
		case "Graph3dComponent":
			value = EConfigComponent.Graph3dComponent;
			return true;
		case "Graph3dEffectComponent":
			value = EConfigComponent.Graph3dEffectComponent;
			return true;
		case "ElementalBoxFoundationComponent":
			value = EConfigComponent.ElementalBoxFoundationComponent;
			return true;
		case "ElementalWellComponent":
			value = EConfigComponent.ElementalWellComponent;
			return true;
		case "StreamingSourceTriggerPointComponent":
			value = EConfigComponent.StreamingSourceTriggerPointComponent;
			return true;
		case "NoiseRemovalComponent":
			value = EConfigComponent.NoiseRemovalComponent;
			return true;
		case "SceneTextComponent":
			value = EConfigComponent.SceneTextComponent;
			return true;
		case "NavMeshComponent":
			value = EConfigComponent.NavMeshComponent;
			return true;
		case "DynamicLevelPlayRandomPointComponent":
			value = EConfigComponent.DynamicLevelPlayRandomPointComponent;
			return true;
		case "DynamicLevelPlayComponent":
			value = EConfigComponent.DynamicLevelPlayComponent;
			return true;
		case "FrequencyPaintComponent":
			value = EConfigComponent.FrequencyPaintComponent;
			return true;
		case "TurntableConnectorComponent":
			value = EConfigComponent.TurntableConnectorComponent;
			return true;
		default:
			value = EConfigComponent.AirWallSpawnerComponent;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[208]
		{
			"AirWallSpawnerComponent", "ActorStateComponent", "BehaviorFlowComponent", "CalculateComponent", "EntitySpawnerComponent", "EventComponent", "FlowComponent", "GrabComponent", "InteractiveComponent", "LampComponent",
			"MoveComponent", "NpcComponent", "RefreshEntityComponent", "RefreshSingleComponent", "RotatorComponent", "RotatorComponent2", "RoleMotionInteractComponent", "SimpleComponent", "SphereComponent", "SphereFactoryComponent",
			"SpringBoardComponent", "SpringComponent", "StateComponent", "SwitcherComponent", "SpawnMonsterComponent", "TalkComponent", "TrampleUe5Component", "TriggerComponent", "ClientTriggerComponent", "TriggerUe5Component",
			"UndergroundComponent", "InteractComponent", "VarComponent", "AiComponent", "LevelAiComponent", "AttributeComponent", "BaseInfoComponent", "RewardComponent", "RefreshComponent", "RefreshGroupComponent",
			"TreasureBoxComponent", "EntityStateComponent", "SceneItemAttributeComponent", "HookLockPoint", "HookFetchComponent", "TargetGearComponent", "TargetGearGroupComponent", "ItemFoundation", "ItemFoundation2", "PullingObjectFoundation",
			"JigsawItem", "JigsawFoundation", "CollectComponent", "TeleControl2", "DestructibleItem", "LevelPlayComponent", "VisionComponent", "VisionCaptureComponent", "EntityGroupComponent", "ResetEntitiesPosComponent",
			"ResetSelfPosComponent", "AdsorbComponent", "TeleportComponent", "TrampleComponent", "NpcPerformComponent", "InteractGearComponent", "LiftComponent", "FollowTrackComponent", "SceneItemLifeCycleComponent", "BubbleComponent",
			"FightInteractComponent", "NearbyTrackingComponent", "EntityPackageComponent", "SkyboxComponent", "StateHintComponent", "EntityVisibleComponent", "CombinedVisibleGroupComponent", "WeaponComponent", "DungeonEntryComponent", "ResurrectionComponent",
			"BuffProducerComponent", "BuffConsumerComponent", "GuideLineCreatorComponent", "InteractAudioComponent", "DropComponent", "AdviseItemComponent", "VisionItemComponent", "MonsterComponent", "CombatComponent", "EntityListComponent",
			"AnimalComponent", "EntityAudioComponent", "EntityStateAudioComponent", "EntityCustomAudioComponent", "SceneItemMovementComponent", "RangeComponent", "ExtraRangeComponent", "TimelineTrackControlComponent", "SplineComponent", "SceneActorRefComponent",
			"EditCustomAoiComponent", "SceneBulletComponent", "TurntableControlComponent", "ConditionListenerComponent", "AttachTargetComponent", "ReboundComponent", "LevitateMagnetComponent", "PhotoTargetComponent", "AiAlertNotifyComponent", "MonsterGachaItemComponent",
			"MonsterGachaBaseComponent", "ProgressBarControlComponent", "ConveyorBeltComponent", "DynamicTeleportComponent", "ExploreSkillInteractComponent", "ExploreSkillInteractGroupComponent", "FanComponent", "PasserbyNpcSpawnComponent", "ModelComponent", "EntityBundleComponent",
			"BeamCastComponent", "BeamReceiveComponent", "TimeStopComponent", "PortalComponent", "NoRenderPortalComponent", "EffectAreaComponent", "PhysicsConstraintComponent", "FollowDecorationComponent", "FollowShooterComponent", "ConnectorComponent",
			"CharacterConnectorComponent", "HitComponent", "DynamicPortalCreatorComponent", "AiGearStrategyComponent", "PickInteractComponent", "LocationSafetyComponent", "BatchBulletCasterComponent", "VehicleComponent", "EnrichmentAreaComponent", "ChessmanComponent",
			"MonitorComponent", "GroupAiComponent", "InhalationAbilityComponent", "InhaledItemComponent", "AirPassageComponent", "RenderSpecifiedRangeComponent", "LevelPrefabPerformComponent", "SceneItemAiComponent", "GravityFlipComponent", "LevelSequenceFrameEventComponent",
			"LevelQteComponent", "WalkingPatternComponent", "LifePointCenterComponent", "HackManagementComponent", "ClientConditionListenerComponent", "TemplateEntitySpawnerComponent", "WindSourceComponent", "SlideRailComponent", "CurveControlComponent", "EntityBatchRefreshComponent",
			"SimpleCombatComponent", "GridObjectComponent", "GodKingFrequencyControllerComponent", "PerformanceOptimizationComponent", "SceneItemEventListenerComponent", "DynamicSpawnMonsterPointComponent", "DynamicSpawnMonsterComponent", "RollBlockComponent", "RollBlockFloorComponent", "RollBlockItemComponent",
			"SunSpiritCollectComponent", "SunSpiritLauncherComponent", "SunSpiritGearComponent", "MotorSlideComponent", "ProceduralVisualComponent", "RoadNetworkNavigationComponent", "DynamicEntityRewardComponent", "FurnitureSlotComponent", "VisionDisplayComponent", "SystemModuleDataSyncComponent",
			"ExhibitComponent", "SlidePerformComponent", "TimeScheduleComponent", "ProjectorComponent", "ProceduralMaterialComponent", "GameplayDataPersistenceComponent", "FlowerPollutionComponent", "QuickHackComponent", "DollGrabMachineComponent", "DollGrabShowcaseComponent",
			"WuWaGoComponent", "DragActorPlayComponent", "PathDrivenActorSpawnerComponent", "ElementalHolderComponent", "ElementalEffectComponent", "IndependentSystemRewardComponent", "Graph3dComponent", "Graph3dEffectComponent", "ElementalBoxFoundationComponent", "ElementalWellComponent",
			"StreamingSourceTriggerPointComponent", "NoiseRemovalComponent", "SceneTextComponent", "NavMeshComponent", "DynamicLevelPlayRandomPointComponent", "DynamicLevelPlayComponent", "FrequencyPaintComponent", "TurntableConnectorComponent"
		};
	}

	public static EConfigComponent[] GetValues()
	{
		return new EConfigComponent[208]
		{
			EConfigComponent.AirWallSpawnerComponent,
			EConfigComponent.ActorStateComponent,
			EConfigComponent.BehaviorFlowComponent,
			EConfigComponent.CalculateComponent,
			EConfigComponent.EntitySpawnerComponent,
			EConfigComponent.EventComponent,
			EConfigComponent.FlowComponent,
			EConfigComponent.GrabComponent,
			EConfigComponent.InteractiveComponent,
			EConfigComponent.LampComponent,
			EConfigComponent.MoveComponent,
			EConfigComponent.NpcComponent,
			EConfigComponent.RefreshEntityComponent,
			EConfigComponent.RefreshSingleComponent,
			EConfigComponent.RotatorComponent,
			EConfigComponent.RotatorComponent2,
			EConfigComponent.RoleMotionInteractComponent,
			EConfigComponent.SimpleComponent,
			EConfigComponent.SphereComponent,
			EConfigComponent.SphereFactoryComponent,
			EConfigComponent.SpringBoardComponent,
			EConfigComponent.SpringComponent,
			EConfigComponent.StateComponent,
			EConfigComponent.SwitcherComponent,
			EConfigComponent.SpawnMonsterComponent,
			EConfigComponent.TalkComponent,
			EConfigComponent.TrampleUe5Component,
			EConfigComponent.TriggerComponent,
			EConfigComponent.ClientTriggerComponent,
			EConfigComponent.TriggerUe5Component,
			EConfigComponent.UndergroundComponent,
			EConfigComponent.InteractComponent,
			EConfigComponent.VarComponent,
			EConfigComponent.AiComponent,
			EConfigComponent.LevelAiComponent,
			EConfigComponent.AttributeComponent,
			EConfigComponent.BaseInfoComponent,
			EConfigComponent.RewardComponent,
			EConfigComponent.RefreshComponent,
			EConfigComponent.RefreshGroupComponent,
			EConfigComponent.TreasureBoxComponent,
			EConfigComponent.EntityStateComponent,
			EConfigComponent.SceneItemAttributeComponent,
			EConfigComponent.HookLockPoint,
			EConfigComponent.HookFetchComponent,
			EConfigComponent.TargetGearComponent,
			EConfigComponent.TargetGearGroupComponent,
			EConfigComponent.ItemFoundation,
			EConfigComponent.ItemFoundation2,
			EConfigComponent.PullingObjectFoundation,
			EConfigComponent.JigsawItem,
			EConfigComponent.JigsawFoundation,
			EConfigComponent.CollectComponent,
			EConfigComponent.TeleControl2,
			EConfigComponent.DestructibleItem,
			EConfigComponent.LevelPlayComponent,
			EConfigComponent.VisionComponent,
			EConfigComponent.VisionCaptureComponent,
			EConfigComponent.EntityGroupComponent,
			EConfigComponent.ResetEntitiesPosComponent,
			EConfigComponent.ResetSelfPosComponent,
			EConfigComponent.AdsorbComponent,
			EConfigComponent.TeleportComponent,
			EConfigComponent.TrampleComponent,
			EConfigComponent.NpcPerformComponent,
			EConfigComponent.InteractGearComponent,
			EConfigComponent.LiftComponent,
			EConfigComponent.FollowTrackComponent,
			EConfigComponent.SceneItemLifeCycleComponent,
			EConfigComponent.BubbleComponent,
			EConfigComponent.FightInteractComponent,
			EConfigComponent.NearbyTrackingComponent,
			EConfigComponent.EntityPackageComponent,
			EConfigComponent.SkyboxComponent,
			EConfigComponent.StateHintComponent,
			EConfigComponent.EntityVisibleComponent,
			EConfigComponent.CombinedVisibleGroupComponent,
			EConfigComponent.WeaponComponent,
			EConfigComponent.DungeonEntryComponent,
			EConfigComponent.ResurrectionComponent,
			EConfigComponent.BuffProducerComponent,
			EConfigComponent.BuffConsumerComponent,
			EConfigComponent.GuideLineCreatorComponent,
			EConfigComponent.InteractAudioComponent,
			EConfigComponent.DropComponent,
			EConfigComponent.AdviseItemComponent,
			EConfigComponent.VisionItemComponent,
			EConfigComponent.MonsterComponent,
			EConfigComponent.CombatComponent,
			EConfigComponent.EntityListComponent,
			EConfigComponent.AnimalComponent,
			EConfigComponent.EntityAudioComponent,
			EConfigComponent.EntityStateAudioComponent,
			EConfigComponent.EntityCustomAudioComponent,
			EConfigComponent.SceneItemMovementComponent,
			EConfigComponent.RangeComponent,
			EConfigComponent.ExtraRangeComponent,
			EConfigComponent.TimelineTrackControlComponent,
			EConfigComponent.SplineComponent,
			EConfigComponent.SceneActorRefComponent,
			EConfigComponent.EditCustomAoiComponent,
			EConfigComponent.SceneBulletComponent,
			EConfigComponent.TurntableControlComponent,
			EConfigComponent.ConditionListenerComponent,
			EConfigComponent.AttachTargetComponent,
			EConfigComponent.ReboundComponent,
			EConfigComponent.LevitateMagnetComponent,
			EConfigComponent.PhotoTargetComponent,
			EConfigComponent.AiAlertNotifyComponent,
			EConfigComponent.MonsterGachaItemComponent,
			EConfigComponent.MonsterGachaBaseComponent,
			EConfigComponent.ProgressBarControlComponent,
			EConfigComponent.ConveyorBeltComponent,
			EConfigComponent.DynamicTeleportComponent,
			EConfigComponent.ExploreSkillInteractComponent,
			EConfigComponent.ExploreSkillInteractGroupComponent,
			EConfigComponent.FanComponent,
			EConfigComponent.PasserbyNpcSpawnComponent,
			EConfigComponent.ModelComponent,
			EConfigComponent.EntityBundleComponent,
			EConfigComponent.BeamCastComponent,
			EConfigComponent.BeamReceiveComponent,
			EConfigComponent.TimeStopComponent,
			EConfigComponent.PortalComponent,
			EConfigComponent.NoRenderPortalComponent,
			EConfigComponent.EffectAreaComponent,
			EConfigComponent.PhysicsConstraintComponent,
			EConfigComponent.FollowDecorationComponent,
			EConfigComponent.FollowShooterComponent,
			EConfigComponent.ConnectorComponent,
			EConfigComponent.CharacterConnectorComponent,
			EConfigComponent.HitComponent,
			EConfigComponent.DynamicPortalCreatorComponent,
			EConfigComponent.AiGearStrategyComponent,
			EConfigComponent.PickInteractComponent,
			EConfigComponent.LocationSafetyComponent,
			EConfigComponent.BatchBulletCasterComponent,
			EConfigComponent.VehicleComponent,
			EConfigComponent.EnrichmentAreaComponent,
			EConfigComponent.ChessmanComponent,
			EConfigComponent.MonitorComponent,
			EConfigComponent.GroupAiComponent,
			EConfigComponent.InhalationAbilityComponent,
			EConfigComponent.InhaledItemComponent,
			EConfigComponent.AirPassageComponent,
			EConfigComponent.RenderSpecifiedRangeComponent,
			EConfigComponent.LevelPrefabPerformComponent,
			EConfigComponent.SceneItemAiComponent,
			EConfigComponent.GravityFlipComponent,
			EConfigComponent.LevelSequenceFrameEventComponent,
			EConfigComponent.LevelQteComponent,
			EConfigComponent.WalkingPatternComponent,
			EConfigComponent.LifePointCenterComponent,
			EConfigComponent.HackManagementComponent,
			EConfigComponent.ClientConditionListenerComponent,
			EConfigComponent.TemplateEntitySpawnerComponent,
			EConfigComponent.WindSourceComponent,
			EConfigComponent.SlideRailComponent,
			EConfigComponent.CurveControlComponent,
			EConfigComponent.EntityBatchRefreshComponent,
			EConfigComponent.SimpleCombatComponent,
			EConfigComponent.GridObjectComponent,
			EConfigComponent.GodKingFrequencyControllerComponent,
			EConfigComponent.PerformanceOptimizationComponent,
			EConfigComponent.SceneItemEventListenerComponent,
			EConfigComponent.DynamicSpawnMonsterPointComponent,
			EConfigComponent.DynamicSpawnMonsterComponent,
			EConfigComponent.RollBlockComponent,
			EConfigComponent.RollBlockFloorComponent,
			EConfigComponent.RollBlockItemComponent,
			EConfigComponent.SunSpiritCollectComponent,
			EConfigComponent.SunSpiritLauncherComponent,
			EConfigComponent.SunSpiritGearComponent,
			EConfigComponent.MotorSlideComponent,
			EConfigComponent.ProceduralVisualComponent,
			EConfigComponent.RoadNetworkNavigationComponent,
			EConfigComponent.DynamicEntityRewardComponent,
			EConfigComponent.FurnitureSlotComponent,
			EConfigComponent.VisionDisplayComponent,
			EConfigComponent.SystemModuleDataSyncComponent,
			EConfigComponent.ExhibitComponent,
			EConfigComponent.SlidePerformComponent,
			EConfigComponent.TimeScheduleComponent,
			EConfigComponent.ProjectorComponent,
			EConfigComponent.ProceduralMaterialComponent,
			EConfigComponent.GameplayDataPersistenceComponent,
			EConfigComponent.FlowerPollutionComponent,
			EConfigComponent.QuickHackComponent,
			EConfigComponent.DollGrabMachineComponent,
			EConfigComponent.DollGrabShowcaseComponent,
			EConfigComponent.WuWaGoComponent,
			EConfigComponent.DragActorPlayComponent,
			EConfigComponent.PathDrivenActorSpawnerComponent,
			EConfigComponent.ElementalHolderComponent,
			EConfigComponent.ElementalEffectComponent,
			EConfigComponent.IndependentSystemRewardComponent,
			EConfigComponent.Graph3dComponent,
			EConfigComponent.Graph3dEffectComponent,
			EConfigComponent.ElementalBoxFoundationComponent,
			EConfigComponent.ElementalWellComponent,
			EConfigComponent.StreamingSourceTriggerPointComponent,
			EConfigComponent.NoiseRemovalComponent,
			EConfigComponent.SceneTextComponent,
			EConfigComponent.NavMeshComponent,
			EConfigComponent.DynamicLevelPlayRandomPointComponent,
			EConfigComponent.DynamicLevelPlayComponent,
			EConfigComponent.FrequencyPaintComponent,
			EConfigComponent.TurntableConnectorComponent
		};
	}

	public static string[] GetNames()
	{
		return new string[208]
		{
			"AirWallSpawnerComponent", "ActorStateComponent", "BehaviorFlowComponent", "CalculateComponent", "EntitySpawnerComponent", "EventComponent", "FlowComponent", "GrabComponent", "InteractiveComponent", "LampComponent",
			"MoveComponent", "NpcComponent", "RefreshEntityComponent", "RefreshSingleComponent", "RotatorComponent", "RotatorComponent2", "RoleMotionInteractComponent", "SimpleComponent", "SphereComponent", "SphereFactoryComponent",
			"SpringBoardComponent", "SpringComponent", "StateComponent", "SwitcherComponent", "SpawnMonsterComponent", "TalkComponent", "TrampleUe5Component", "TriggerComponent", "ClientTriggerComponent", "TriggerUe5Component",
			"UndergroundComponent", "InteractComponent", "VarComponent", "AiComponent", "LevelAiComponent", "AttributeComponent", "BaseInfoComponent", "RewardComponent", "RefreshComponent", "RefreshGroupComponent",
			"TreasureBoxComponent", "EntityStateComponent", "SceneItemAttributeComponent", "HookLockPoint", "HookFetchComponent", "TargetGearComponent", "TargetGearGroupComponent", "ItemFoundation", "ItemFoundation2", "PullingObjectFoundation",
			"JigsawItem", "JigsawFoundation", "CollectComponent", "TeleControl2", "DestructibleItem", "LevelPlayComponent", "VisionComponent", "VisionCaptureComponent", "EntityGroupComponent", "ResetEntitiesPosComponent",
			"ResetSelfPosComponent", "AdsorbComponent", "TeleportComponent", "TrampleComponent", "NpcPerformComponent", "InteractGearComponent", "LiftComponent", "FollowTrackComponent", "SceneItemLifeCycleComponent", "BubbleComponent",
			"FightInteractComponent", "NearbyTrackingComponent", "EntityPackageComponent", "SkyboxComponent", "StateHintComponent", "EntityVisibleComponent", "CombinedVisibleGroupComponent", "WeaponComponent", "DungeonEntryComponent", "ResurrectionComponent",
			"BuffProducerComponent", "BuffConsumerComponent", "GuideLineCreatorComponent", "InteractAudioComponent", "DropComponent", "AdviseItemComponent", "VisionItemComponent", "MonsterComponent", "CombatComponent", "EntityListComponent",
			"AnimalComponent", "EntityAudioComponent", "EntityStateAudioComponent", "EntityCustomAudioComponent", "SceneItemMovementComponent", "RangeComponent", "ExtraRangeComponent", "TimelineTrackControlComponent", "SplineComponent", "SceneActorRefComponent",
			"EditCustomAoiComponent", "SceneBulletComponent", "TurntableControlComponent", "ConditionListenerComponent", "AttachTargetComponent", "ReboundComponent", "LevitateMagnetComponent", "PhotoTargetComponent", "AiAlertNotifyComponent", "MonsterGachaItemComponent",
			"MonsterGachaBaseComponent", "ProgressBarControlComponent", "ConveyorBeltComponent", "DynamicTeleportComponent", "ExploreSkillInteractComponent", "ExploreSkillInteractGroupComponent", "FanComponent", "PasserbyNpcSpawnComponent", "ModelComponent", "EntityBundleComponent",
			"BeamCastComponent", "BeamReceiveComponent", "TimeStopComponent", "PortalComponent", "NoRenderPortalComponent", "EffectAreaComponent", "PhysicsConstraintComponent", "FollowDecorationComponent", "FollowShooterComponent", "ConnectorComponent",
			"CharacterConnectorComponent", "HitComponent", "DynamicPortalCreatorComponent", "AiGearStrategyComponent", "PickInteractComponent", "LocationSafetyComponent", "BatchBulletCasterComponent", "VehicleComponent", "EnrichmentAreaComponent", "ChessmanComponent",
			"MonitorComponent", "GroupAiComponent", "InhalationAbilityComponent", "InhaledItemComponent", "AirPassageComponent", "RenderSpecifiedRangeComponent", "LevelPrefabPerformComponent", "SceneItemAiComponent", "GravityFlipComponent", "LevelSequenceFrameEventComponent",
			"LevelQteComponent", "WalkingPatternComponent", "LifePointCenterComponent", "HackManagementComponent", "ClientConditionListenerComponent", "TemplateEntitySpawnerComponent", "WindSourceComponent", "SlideRailComponent", "CurveControlComponent", "EntityBatchRefreshComponent",
			"SimpleCombatComponent", "GridObjectComponent", "GodKingFrequencyControllerComponent", "PerformanceOptimizationComponent", "SceneItemEventListenerComponent", "DynamicSpawnMonsterPointComponent", "DynamicSpawnMonsterComponent", "RollBlockComponent", "RollBlockFloorComponent", "RollBlockItemComponent",
			"SunSpiritCollectComponent", "SunSpiritLauncherComponent", "SunSpiritGearComponent", "MotorSlideComponent", "ProceduralVisualComponent", "RoadNetworkNavigationComponent", "DynamicEntityRewardComponent", "FurnitureSlotComponent", "VisionDisplayComponent", "SystemModuleDataSyncComponent",
			"ExhibitComponent", "SlidePerformComponent", "TimeScheduleComponent", "ProjectorComponent", "ProceduralMaterialComponent", "GameplayDataPersistenceComponent", "FlowerPollutionComponent", "QuickHackComponent", "DollGrabMachineComponent", "DollGrabShowcaseComponent",
			"WuWaGoComponent", "DragActorPlayComponent", "PathDrivenActorSpawnerComponent", "ElementalHolderComponent", "ElementalEffectComponent", "IndependentSystemRewardComponent", "Graph3dComponent", "Graph3dEffectComponent", "ElementalBoxFoundationComponent", "ElementalWellComponent",
			"StreamingSourceTriggerPointComponent", "NoiseRemovalComponent", "SceneTextComponent", "NavMeshComponent", "DynamicLevelPlayRandomPointComponent", "DynamicLevelPlayComponent", "FrequencyPaintComponent", "TurntableConnectorComponent"
		};
	}
}
