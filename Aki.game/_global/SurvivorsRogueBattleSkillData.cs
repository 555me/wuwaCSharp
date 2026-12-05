using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.GameMainView.Data;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

public class SurvivorsRogueBattleSkillData : BattleSkillDataBase
{
	private bool IsEnableInternal = true;

	private readonly int SkillId;

	private Nullable SkillButtonConfig;

	private SSkillInfo? SkillConfig;

	private GroupSkillCdInfo? GroupSkillCdInfo;

	private EntityHandle? EntityHandle;

	private CharacterSkillComponent? CharacterSkillComponent;

	private CharacterSkillCdComponent? CharacterSkillCdComponent;

	private bool IsCdVisibleInternal = true;

	public SurvivorsRogueBattleSkillData(int skillId)
	{
		SkillId = skillId;
	}

	protected override void OnInitData()
	{
		if (SkillId == 0)
		{
			return;
		}
		EntityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (EntityHandle != null)
		{
			WorldEntity entity = EntityHandle.Entity;
			if (entity != null)
			{
				CharacterSkillCdComponent = ((Entity)entity).GetComponent<CharacterSkillCdComponent>();
				CharacterSkillComponent = ((Entity)entity).GetComponent<CharacterSkillComponent>();
			}
		}
		if (GetActionName() == "闪避")
		{
			IsCdVisibleInternal = false;
			SkillConfig = CharacterSkillComponent?.GetSkillInfo(SkillId);
		}
		else
		{
			SkillButtonConfig = GetActiveSkillButtonConfig();
		}
		GroupSkillCdInfo = CharacterSkillCdComponent?.GetGroupSkillCdInfo(SkillId);
	}

	private Nullable GetActiveSkillButtonConfig()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SkillGameplayButton> readOnlyList = SurvivorsRogueConfig.Instance?.GetSkillButtonConfigByType(2);
		if (readOnlyList == null)
		{
			return null;
		}
		int curRoleId = SurvivorsRogueModel.Instance.CurRoleId;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			SkillGameplayButton value = readOnlyList[i];
			if (value.ActionName == GetActionName() && value.RoleId == curRoleId)
			{
				return value;
			}
		}
		return null;
	}

	public void RefreshSkillCd()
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

	public override int GetSkillId()
	{
		return SkillId;
	}

	public override string? GetSkillTexturePath()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (GetActionName() == "闪避")
		{
			SSkillInfo? skillConfig = SkillConfig;
			if (skillConfig == null)
			{
				return null;
			}
			FSoftObjectPath skillIcon = skillConfig.SkillIcon;
			if (skillIcon == null)
			{
				return null;
			}
			return ((object)skillIcon.AssetPathName/*cast due to constrained. prefix*/).ToString();
		}
		ref Nullable skillButtonConfig = ref SkillButtonConfig;
		if (!skillButtonConfig.HasValue)
		{
			return null;
		}
		SkillGameplayButton valueOrDefault = skillButtonConfig.GetValueOrDefault();
		return valueOrDefault.SkillIcon;
	}

	public override EInputAction GetActionType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonConfig.HasValue)
		{
			SkillGameplayButton value = SkillButtonConfig.Value;
			return (EInputAction)(byte)value.ButtonType;
		}
		return EInputAction.闪避;
	}

	public override ESkillButtonType GetButtonType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (SkillButtonConfig.HasValue)
		{
			SkillGameplayButton value = SkillButtonConfig.Value;
			return (ESkillButtonType)value.ButtonType;
		}
		return ESkillButtonType.闪避;
	}

	public override bool IsEnable()
	{
		return IsEnableInternal;
	}

	public override GroupSkillCdInfo? GetGroupSkillCdInfo()
	{
		return GroupSkillCdInfo;
	}

	public override bool HasCdComponent()
	{
		return true;
	}

	public override float GetSkillRemainingCoolDown()
	{
		if (GroupSkillCdInfo != null)
		{
			return GroupSkillCdInfo.CurRemainingCd;
		}
		return 0f;
	}

	public override bool IsCdVisible()
	{
		return IsCdVisibleInternal;
	}
}
