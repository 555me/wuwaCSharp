using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.GameMainView.Data;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

public class KurotatoBattleSkillData : BattleSkillDataBase
{
	private bool IsEnableInternal = true;

	private readonly int SkillId;

	private SSkillInfo? SkillConfig;

	private GroupSkillCdInfo? GroupSkillCdInfo;

	private EntityHandle? EntityHandle;

	private CharacterSkillComponent? CharacterSkillComponent;

	private CharacterSkillCdComponent? CharacterSkillCdComponent;

	public KurotatoBattleSkillData(int skillId)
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
		SkillConfig = CharacterSkillComponent?.GetSkillInfo(SkillId);
		GroupSkillCdInfo = CharacterSkillCdComponent?.GetGroupSkillCdInfo(SkillId);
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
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

	public override EInputAction GetActionType()
	{
		return EInputAction.闪避;
	}

	public override ESkillButtonType GetButtonType()
	{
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
		return true;
	}
}
