using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class CharacterUtils
{
	public static bool IsCharacterMonsterOrSummoned(EntityHandle? entityHandle)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		if (component.IsCharacterMonster())
		{
			return true;
		}
		if (component.IsSummonByCharacterMonster())
		{
			return true;
		}
		return false;
	}

	public static bool CanCharacterMonsterOrSummonedDisplayEffect(EntityHandle? entityHandle)
	{
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		if (component.IsCharacterMonster())
		{
			return HasPerformanceAuthority(entityHandle);
		}
		if (component.IsSummonByCharacterMonster())
		{
			return HasPerformanceAuthority(CreatureModel.Instance.GetEntity(component.GetSummonerId()));
		}
		return true;
	}

	private static bool HasPerformanceAuthority(EntityHandle? entityHandle)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (entityHandle == null || !entityHandle.Valid)
		{
			return false;
		}
		CreatureDataComponent component = ((Entity)entityHandle.Entity).GetComponent<CreatureDataComponent>();
		CharacterSkillComponent component2 = ((Entity)entityHandle.Entity).GetComponent<CharacterSkillComponent>();
		BaseTagComponent component3 = ((Entity)entityHandle.Entity).GetComponent<BaseTagComponent>();
		Nullable val = null;
		MonsterComponent? monsterComponent = component.GetMonsterComponent();
		int? num = ((monsterComponent != null) ? new int?(monsterComponent.FightConfigId) : ((int?)null));
		if (num.HasValue && num.Value != 0)
		{
			val = ConfigMonsterBattleConfById.GetConfig(num.Value, true);
		}
		int roleId = component.GetRoleId();
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
		if (baseRoleId != 0)
		{
			val = ConfigMonsterBattleConfByRoleId.GetConfig(baseRoleId, true);
		}
		if (val.HasValue)
		{
			MonsterBattleConf value = val.Value;
			IReadOnlyList<MonsterPerformanceConf> configList = ConfigMonsterPerformanceConfById.GetConfigList(value.MonsterPerformanceId, true);
			int value2 = component2.CurrentSkill?.SkillId ?? 0;
			if (configList != null)
			{
				foreach (MonsterPerformanceConf item in configList)
				{
					MonsterPerformanceConf current = item;
					int[] skillIdsArray = current.GetSkillIdsArray();
					if (skillIdsArray != null && Array.IndexOf(skillIdsArray, value2) >= 0)
					{
						string tag = current.Tag;
						if (tag == null)
						{
							return true;
						}
						int tagIdByName = GameplayTagUtils.GetTagIdByName(tag);
						if (tagIdByName != 0 && component3.HasTag(tagIdByName))
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public static int GetHuluModelId(int partyId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCalabashMeshById.GetConfig(partyId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)29, "势力.xlsx里没有配葫芦模型ID", new ReadOnlySpan<(string, object)>(("partyId", (object)partyId)));
			return 0;
		}
		CalabashMesh value = config.Value;
		return value.MeshId;
	}

	public static string GetMovementModeName(EMovementMode movementMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		return (int)movementMode switch
		{
			0 => "MOVE_None", 
			1 => "MOVE_Walking", 
			2 => "MOVE_NavWalking", 
			3 => "MOVE_Falling", 
			4 => "MOVE_Swimming", 
			5 => "MOVE_Flying", 
			6 => "MOVE_Custom", 
			7 => "MOVE_WalkingOnAir", 
			_ => "请补充运动模式定义", 
		};
	}

	public static string GetCustomMovementModeName(int customMovementMode)
	{
		return customMovementMode switch
		{
			0 => "CUSTOM_MOVEMENTMODE_CLIMB", 
			1 => "CUSTOM_MOVEMENTMODE_SWIM", 
			2 => "CUSTOM_MOVEMENTMODE_GLIDE", 
			3 => "CUSTOM_MOVEMENTMODE_PENDULUM", 
			4 => "CUSTOM_MOVEMENTMODE_SLIDE", 
			5 => "CUSTOM_MOVEMENTMODE_UP_TO_WALK_ON_WATER", 
			6 => "CUSTOM_MOVEMENTMODE_LEISURE", 
			7 => "CUSTOM_MOVEMENTMODE_SOAR", 
			8 => "CUSTOM_MOVEMENTMODE_SKI", 
			9 => "CUSTOM_MOVEMENTMODE_ROLL", 
			10 => "CUSTOM_MOVEMENTMODE_KITE", 
			11 => "CUSTOM_MOVEMENTMODE_RIDE", 
			12 => "CUSTOM_MOVEMENTMODE_RAIL_SLIDE", 
			13 => "CUSTOM_MOVEMENTMODE_SPLINE_CLIMB", 
			14 => "CUSTOM_MOVEMENTMODE_SWING", 
			15 => "CUSTOM_MOVEMENTMODE_FLOATING", 
			16 => "CUSTOM_MOVEMENTMODE_MECH_HOVER", 
			17 => "CUSTOM_MOVEMENTMODE_MECH_JET_FLIGHT", 
			18 => "CUSTOM_MOVEMENTMODE_DIVING", 
			19 => "CUSTOM_MOVEMENTMODE_FLOWER_FLYING", 
			20 => "CUSTOM_MOVEMENTMODE_BUD_CLIMBING", 
			50 => "CUSTOM_MOVEMENTMODE_EXTERNALLY_DRIVEN", 
			_ => "请补充自定义运动模式定义", 
		};
	}

	public static string GetVehicleMovementModeName(EKuroVehicleMovementMode customMovementMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		return (int)customMovementMode switch
		{
			0 => "KURO_VEHICLE_MOVE_None", 
			1 => "KURO_VEHICLE_MOVE_Falling", 
			2 => "KURO_VEHICLE_MOVE_Shipping", 
			3 => "KURO_VEHICLE_MOVE_Motorcycling", 
			4 => "KURO_VEHICLE_MOVE_Custom", 
			_ => "请补充载具运动模式定义", 
		};
	}

	public static bool CanEntityPossessedByAi(EntityHandle entityHandle)
	{
		return CanEntityPossessedByAi(entityHandle, requireAiConfig: true);
	}

	private static bool CanEntityPossessedByAi(EntityHandle entityHandle, bool requireAiConfig)
	{
		WorldEntity entity = entityHandle.Entity;
		if (entity == null || !((Entity)entity).IsInit)
		{
			return false;
		}
		BaseDeathComponent component = ((Entity)entity).GetComponent<BaseDeathComponent>();
		if (component == null || component.IsDead())
		{
			return false;
		}
		CharacterAiComponent component2 = ((Entity)entity).GetComponent<CharacterAiComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (requireAiConfig)
		{
			return component2.HasAiConfig();
		}
		return true;
	}

	public static bool SetEntityPossessedByAi(EntityHandle entityHandle, string reason)
	{
		return SetEntityPossessedByAiInternal(entityHandle, reason, null);
	}

	public static bool SetEntityPossessedByAi(EntityHandle entityHandle, string reason, UBehaviorTree behaviorTree)
	{
		if (behaviorTree == null || !((UnrealObject)behaviorTree).IsValid())
		{
			return false;
		}
		return SetEntityPossessedByAiInternal(entityHandle, reason, behaviorTree);
	}

	private static bool SetEntityPossessedByAiInternal(EntityHandle entityHandle, string reason, UBehaviorTree? behaviorTree)
	{
		if (!CanEntityPossessedByAi(entityHandle, behaviorTree == null))
		{
			return false;
		}
		WorldEntity entity = entityHandle.Entity;
		CharacterAiComponent component = ((Entity)entity).GetComponent<CharacterAiComponent>();
		if (component == null)
		{
			return false;
		}
		bool flag = behaviorTree != null && component.IsPlayerBehaviorTreeControlled;
		if (component.IsActorUnderControl() && !flag)
		{
			return behaviorTree == null;
		}
		CharacterInputComponent component2 = ((Entity)entity).GetComponent<CharacterInputComponent>();
		CharacterActorComponent component3 = ((Entity)entity).GetComponent<CharacterActorComponent>();
		CharacterMoveComponent component4 = ((Entity)entity).GetComponent<CharacterMoveComponent>();
		BP_CharacterController_C bP_CharacterController_C = component2?.CharacterController;
		if (behaviorTree != null)
		{
			if (component3 != null && component2 != null && component4 != null && bP_CharacterController_C != null && ((UnrealObject)bP_CharacterController_C).IsValid())
			{
				APlayerController? playerController = Global.PlayerController;
				if ((object)((playerController != null) ? ((AController)playerController).Pawn : null) == component3.Actor)
				{
					goto IL_011e;
				}
				if (flag)
				{
					APlayerController? playerController2 = Global.PlayerController;
					if (playerController2 != null && ((UnrealObject)playerController2).IsValid() && ((AController)Global.PlayerController).Pawn == null && (object)bP_CharacterController_C == Global.PlayerController && SceneTeamModel.Instance.GetCurrentEntity?.Id == entityHandle.Id)
					{
						goto IL_011e;
					}
				}
			}
			goto IL_0126;
		}
		goto IL_0128;
		IL_0128:
		if (flag && !StopPlayerBehaviorTreeControl(entityHandle, restorePlayerControl: false))
		{
			return false;
		}
		component2?.ClearMoveVectorCache();
		if (behaviorTree == null)
		{
			component2?.SetActive(value: false);
		}
		component3?.ClearInput();
		component4?.StopMove(isStop: false, reason);
		if (!flag)
		{
			component3?.RestoreDefaultController();
		}
		component4?.StopAllAddMove();
		if (behaviorTree != null)
		{
			if (!component.PerformPossess(behaviorTree))
			{
				SetEntityPossessedByPlayerInternal(entityHandle, restoreLegacyInput: false);
				return false;
			}
			component2.BeginPlayerAiInput(bP_CharacterController_C);
			CameraController.Instance.OnPossess((APawn?)(object)component3.Actor);
			return true;
		}
		component.SetAiEnableByPlayerControl(enable: true);
		component.PerformPossess();
		return true;
		IL_0126:
		return false;
		IL_011e:
		if (!component.CanStartPlayerBehaviorTree())
		{
			goto IL_0126;
		}
		goto IL_0128;
	}

	public static bool StopPlayerBehaviorTreeControl(EntityHandle entityHandle, bool restorePlayerControl = true)
	{
		WorldEntity? entity = entityHandle.Entity;
		CharacterAiComponent characterAiComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterAiComponent>() : null);
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		CharacterInputComponent characterInputComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterInputComponent>() : null);
		CharacterMoveComponent characterMoveComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterMoveComponent>() : null);
		APlayerController playerController = Global.PlayerController;
		if (entityHandle.Valid && characterAiComponent != null && characterActorComponent != null)
		{
			TsBaseCharacter actor = characterActorComponent.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				if (!characterAiComponent.IsPlayerBehaviorTreeControlled)
				{
					return true;
				}
				if (restorePlayerControl && playerController != null && ((UnrealObject)playerController).IsValid() && ((object)((AController)playerController).Pawn == characterActorComponent.Actor || (((AController)playerController).Pawn == null && SceneTeamModel.Instance.GetCurrentEntity?.Id == entityHandle.Id)))
				{
					return SetEntityPossessedByPlayer(entityHandle);
				}
				characterAiComponent.SetAiEnableByPlayerControl(enable: false);
				((AController)characterAiComponent.TsAiController).UnPossess();
				characterMoveComponent?.StopMove(isStop: false, "StopPlayerBehaviorTreeControl");
				characterInputComponent?.ClearMoveVectorCache();
				return !characterAiComponent.IsActorUnderControl();
			}
		}
		return false;
	}

	public static bool SetEntityPossessedByPlayer(EntityHandle entityHandle)
	{
		WorldEntity? entity = entityHandle.Entity;
		bool restoreLegacyInput = entity == null || ((Entity)entity).GetComponent<CharacterAiComponent>()?.HasPlayerBehaviorTreeOverride != true;
		return SetEntityPossessedByPlayerInternal(entityHandle, restoreLegacyInput);
	}

	private static bool SetEntityPossessedByPlayerInternal(EntityHandle entityHandle, bool restoreLegacyInput)
	{
		WorldEntity entity = entityHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		CharacterInputComponent characterInputComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterInputComponent>() : null);
		CharacterMoveComponent characterMoveComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterMoveComponent>() : null);
		APlayerController playerController = Global.PlayerController;
		if (entityHandle.Valid && characterActorComponent != null)
		{
			TsBaseCharacter actor = characterActorComponent.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true && characterInputComponent != null && characterMoveComponent != null && playerController != null && ((UnrealObject)playerController).IsValid() && (((AController)playerController).Pawn == null || (object)((AController)playerController).Pawn == characterActorComponent.Actor))
			{
				((Entity)entity).GetComponent<CharacterAiComponent>()?.SetAiEnableByPlayerControl(enable: false);
				if ((object)((AController)playerController).Pawn != characterActorComponent.Actor)
				{
					((UActorComponent)((ACharacter)characterActorComponent.Actor).Mesh).AddTickPrerequisiteActor((AActor)(object)playerController);
					((AController)playerController).Possess((APawn)(object)characterActorComponent.Actor);
				}
				characterMoveComponent.StopMove(isStop: false, "SetEntityPossessedByPlayer");
				characterInputComponent.ClearMoveVectorCache();
				if (restoreLegacyInput)
				{
					characterInputComponent.SetActive(value: true);
				}
				return (object)((AController)playerController).Pawn == characterActorComponent.Actor;
			}
		}
		return false;
	}

	public static EntityHandle? GetPlayerMecha(int? playerId = null)
	{
		int playerId2 = playerId ?? CreatureModel.Instance.GetPlayerId();
		SceneTeamPlayer teamPlayerData = SceneTeamModel.Instance.GetTeamPlayerData(playerId2);
		if (teamPlayerData == null)
		{
			return null;
		}
		SceneTeamGroup currentGroup = teamPlayerData.GetCurrentGroup();
		if (currentGroup == null)
		{
			return null;
		}
		return CreatureModel.Instance.GetEntity(currentGroup.GetMecha()?.CreatureDataId ?? 0);
	}

	public static long GetMechaDriver(int? playerId = null)
	{
		EntityHandle playerMecha = GetPlayerMecha(playerId ?? CreatureModel.Instance.GetPlayerId());
		if (playerMecha == null || !playerMecha.Valid)
		{
			return 0L;
		}
		WorldEntity? entity = playerMecha.Entity;
		return (((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null)?.GetDriver()).GetValueOrDefault();
	}

	public static void SetMechaDriver(long creatureDataId, int? playerId = null)
	{
		EntityHandle playerMecha = GetPlayerMecha(playerId ?? CreatureModel.Instance.GetPlayerId());
		if (playerMecha != null && playerMecha.Valid)
		{
			WorldEntity? entity = playerMecha.Entity;
			MechaPerformComponent mechaPerformComponent = ((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null);
			if (creatureDataId == 0L)
			{
				mechaPerformComponent?.ClearDriver();
			}
			else
			{
				mechaPerformComponent?.SetDriver(creatureDataId);
			}
		}
	}

	public static void ClearMechaDriver(bool clearLast = false, int? playerId = null)
	{
		EntityHandle playerMecha = GetPlayerMecha(playerId ?? CreatureModel.Instance.GetPlayerId());
		if (playerMecha != null && playerMecha.Valid)
		{
			WorldEntity? entity = playerMecha.Entity;
			((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null)?.ClearDriver(clearLast);
		}
	}

	public static void RestoreMechaDriver(int? playerId = null)
	{
		EntityHandle playerMecha = GetPlayerMecha(playerId ?? CreatureModel.Instance.GetPlayerId());
		if (playerMecha != null && playerMecha.Valid)
		{
			WorldEntity? entity = playerMecha.Entity;
			MechaPerformComponent mechaPerformComponent = ((entity != null) ? ((Entity)entity).GetComponent<MechaPerformComponent>() : null);
			long? num = mechaPerformComponent?.GetLastDriver();
			if (!num.HasValue || num == 0)
			{
				mechaPerformComponent?.ClearDriver();
			}
			else
			{
				mechaPerformComponent?.SetDriver(num.Value);
			}
		}
	}
}
