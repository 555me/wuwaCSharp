using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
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
}
