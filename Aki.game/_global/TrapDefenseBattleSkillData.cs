using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.GameMainView.Data;
using CSharpScript.Game.Module.SkillButtonUi;

public class TrapDefenseBattleSkillData : BattleSkillDataBase
{
	protected float LongPressTime;

	protected Nullable Config;

	protected EntityHandle? EntityHandle;

	protected BaseTagComponent? GameplayTagComponent;

	protected CharacterSkillCdComponent? CharacterSkillCdComponent;

	protected string? SkillTexturePath;

	protected bool IsEnableInternal = true;

	private bool IsBuilding;

	protected override void OnInitData()
	{
		Config = GetSkillDataConfig(GetActionName());
		EntityHandle = SceneTeamModel.Instance.GetCurrentEntity;
		if (EntityHandle != null)
		{
			WorldEntity entity = EntityHandle.Entity;
			if (entity != null)
			{
				GameplayTagComponent = ((Entity)entity).GetComponent<BaseTagComponent>();
				CharacterSkillCdComponent = ((Entity)entity).GetComponent<CharacterSkillCdComponent>();
			}
		}
		if (Config.HasValue)
		{
			InitSkill();
		}
	}

	protected virtual void InitSkill()
	{
		RefreshSkillTexturePath();
	}

	protected Nullable GetSkillDataConfig(string actionName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SkillGameplayButton> trapDefenseSkillButtonConfigByType = TrapDefenseConfig.Instance.GetTrapDefenseSkillButtonConfigByType(1);
		if (trapDefenseSkillButtonConfigByType != null)
		{
			for (int i = 0; i < trapDefenseSkillButtonConfigByType.Count; i++)
			{
				SkillGameplayButton value = trapDefenseSkillButtonConfigByType[i];
				if (value.ActionName == actionName)
				{
					return value;
				}
			}
		}
		return null;
	}

	protected virtual void RefreshSkillTexturePath()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			SkillGameplayButton value = Config.Value;
			SkillTexturePath = value.SkillIcon;
		}
	}

	public override string? GetSkillTexturePath()
	{
		return SkillTexturePath;
	}

	public override void RefreshLongPressTime()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			SkillGameplayButton value = Config.Value;
			LongPressTime = (float)value.LongPressTime / 1000f;
		}
	}

	public override double GetLongPressTime()
	{
		return LongPressTime;
	}

	public override bool? GetIsLongPressControlCamera()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			return false;
		}
		SkillGameplayButton value = Config.Value;
		return value.IsLongPressControlCamera;
	}

	public override EInputAction GetActionType()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			return EInputAction.None;
		}
		SkillGameplayButton value = Config.Value;
		return (EInputAction)(byte)value.ButtonType;
	}

	public override ESkillButtonType GetButtonType()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			return ESkillButtonType.None;
		}
		SkillGameplayButton value = Config.Value;
		return (ESkillButtonType)value.ButtonType;
	}

	public override bool IsEnable()
	{
		return IsEnableInternal;
	}

	public void SetEnable(bool enable)
	{
		IsEnableInternal = enable;
	}

	public void SetVisible(bool visible)
	{
		IsVisibleInternal = visible;
	}

	public virtual void RefreshSkillCd()
	{
		if (CharacterSkillCdComponent != null)
		{
			GroupSkillCdInfo groupSkillCdInfo = GetGroupSkillCdInfo();
			if (groupSkillCdInfo == null || groupSkillCdInfo.RemainingCount <= 0)
			{
				IsEnableInternal = false;
				return;
			}
		}
		IsEnableInternal = true;
	}

	public void SetIsBuilding(bool isBuilding)
	{
		IsBuilding = isBuilding;
	}

	public override bool IsCdVisible()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (IsBuilding)
		{
			return false;
		}
		int? followerProxyId = TowerDefensePlayerController.GetFollowerProxyId();
		if (!followerProxyId.HasValue)
		{
			return false;
		}
		Nullable auxiliaryById = TrapDefenseConfig.Instance.GetAuxiliaryById(followerProxyId.Value);
		if (!auxiliaryById.HasValue)
		{
			return false;
		}
		TrapDefenseAuxiliary valueOrDefault = auxiliaryById.GetValueOrDefault();
		return valueOrDefault.CDSkill == 1;
	}

	public override string? GetSkillIconName()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			return null;
		}
		if (GetActionName() == "塔防射击" && !IsBuilding)
		{
			return null;
		}
		SkillGameplayButton value = Config.Value;
		return value.Name;
	}
}
