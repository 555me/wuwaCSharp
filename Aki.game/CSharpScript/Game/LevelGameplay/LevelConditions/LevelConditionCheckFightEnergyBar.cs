using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFightEnergyBar : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("机制条状态"));
		if (num < 0 || num > 2)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的机制条状态只能是0，1", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		SpecialEnergyAttributeIdInfo currentSpecialEnergyAttributeId = GetCurrentSpecialEnergyAttributeId((Entity)(object)getCurrentEntity.Entity);
		if (currentSpecialEnergyAttributeId == null)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "查询角色特殊能量条属性错误", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		float? num2 = ((Entity)getCurrentEntity.Entity).GetComponent<BaseAttributeComponent>()?.GetCurrentValue(currentSpecialEnergyAttributeId.AttributeId);
		float? num3 = ((Entity)getCurrentEntity.Entity).GetComponent<BaseAttributeComponent>()?.GetCurrentValue(currentSpecialEnergyAttributeId.MaxAttributeId);
		if (num2 == 0f && num == 0)
		{
			return true;
		}
		if (num2 > 0f && num2 < num3 && num == 2)
		{
			return true;
		}
		if (num2 >= num3 && num == 1)
		{
			return true;
		}
		return false;
	}

	public SpecialEnergyAttributeIdInfo? GetCurrentSpecialEnergyAttributeId(Entity entity)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return null;
		}
		Nullable roleConfig = GetRoleConfig(entity);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleInfo value = roleConfig.Value;
		int specialEnergyBarId = value.SpecialEnergyBarId;
		SpecialEnergyBarInfo specialEnergyBarInfo = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(specialEnergyBarId);
		if (specialEnergyBarInfo == null)
		{
			return null;
		}
		if (specialEnergyBarInfo.TagEnergyBarIdMap == null || specialEnergyBarInfo.TagEnergyBarIdMap.Count <= 0)
		{
			return new SpecialEnergyAttributeIdInfo
			{
				AttributeId = (EAttributeType)specialEnergyBarInfo.AttributeId,
				MaxAttributeId = (EAttributeType)specialEnergyBarInfo.MaxAttributeId
			};
		}
		foreach (KeyValuePair<int, int> item in specialEnergyBarInfo.TagEnergyBarIdMap)
		{
			int key = item.Key;
			int value2 = item.Value;
			if (component.HasTag(key))
			{
				SpecialEnergyBarInfo specialEnergyBarInfo2 = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(value2);
				if (specialEnergyBarInfo2 != null)
				{
					return new SpecialEnergyAttributeIdInfo
					{
						AttributeId = (EAttributeType)specialEnergyBarInfo2.AttributeId,
						MaxAttributeId = (EAttributeType)specialEnergyBarInfo2.MaxAttributeId
					};
				}
			}
		}
		return null;
	}

	public Nullable GetRoleConfig(Entity entity)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return null;
		}
		int roleId = component.GetRoleId();
		return RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleConfig();
	}

	public SpecialEnergyAttributeIdInfo? GetDefaultSpecialEnergyAttributeId(Entity entity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = GetRoleConfig(entity);
		if (!roleConfig.HasValue)
		{
			return null;
		}
		RoleInfo value = roleConfig.Value;
		int specialEnergyBarId = value.SpecialEnergyBarId;
		SpecialEnergyBarInfo specialEnergyBarInfo = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(specialEnergyBarId);
		if (specialEnergyBarInfo == null)
		{
			return null;
		}
		return new SpecialEnergyAttributeIdInfo
		{
			AttributeId = (EAttributeType)specialEnergyBarInfo.AttributeId,
			MaxAttributeId = (EAttributeType)specialEnergyBarInfo.MaxAttributeId
		};
	}
}
