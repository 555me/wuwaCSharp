using System;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBattleExploreSkillData : TrapDefenseBattleSkillData
{
	private const string SKILL_NONE_PATH = "T_IconSkillNone";

	protected int ExploreSkillId;

	private bool IsUseItem => RouletteModel.Instance.IsEquipItemSelectOn;

	protected override void RefreshSkillTexturePath()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_IconSkillNone");
		Nullable trapDefenseItemByExploreToolId = TrapDefenseConfig.Instance.GetTrapDefenseItemByExploreToolId(ExploreSkillId);
		if (!trapDefenseItemByExploreToolId.HasValue)
		{
			SkillTexturePath = resourcePath;
			return;
		}
		TrapDefenseModel instance = TrapDefenseModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			TrapDefenseBattleInventoryData battleInventoryData = instance.BattleInventoryData;
			TrapDefenseItem value = trapDefenseItemByExploreToolId.Value;
			obj = battleInventoryData.GetItemData(value.Id);
		}
		TrapDefenseBattleItemData trapDefenseBattleItemData = (TrapDefenseBattleItemData)obj;
		if (trapDefenseBattleItemData == null || trapDefenseBattleItemData.InventoryCount <= 0)
		{
			SkillTexturePath = resourcePath;
			return;
		}
		SkillTexturePath = RouletteModel.Instance.CurrentExploreSkillIcon;
		if (string.IsNullOrEmpty(SkillTexturePath))
		{
			if (!Config.HasValue)
			{
				SkillTexturePath = resourcePath;
				return;
			}
			SkillGameplayButton value2 = Config.Value;
			SkillTexturePath = value2.SkillIcon;
		}
	}

	public override bool IsEnableLongPress()
	{
		return true;
	}

	public override bool IsEnableInput()
	{
		return IsEnableInternal;
	}

	public override bool IsEquippedItemBanReqUse()
	{
		if (IsUseItem)
		{
			return RouletteModel.Instance.IsEquippedItemBanReqUse();
		}
		return false;
	}

	public override bool IsSkillInItemUseCd()
	{
		if (!IsSkillInItemUseBuffCd())
		{
			return IsSkillInItemUseSkillCd();
		}
		return true;
	}

	public override bool IsSkillInItemUseBuffCd()
	{
		if (IsUseItem && !IsExploreAsFight)
		{
			return RouletteModel.Instance.IsEquipItemInBuffCd();
		}
		return false;
	}

	public override bool IsSkillInItemUseSkillCd()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (IsUseItem && CharacterSkillCdComponent != null && !IsExploreAsFight)
		{
			Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(RouletteModel.Instance.CurrentEquipItemId);
			if (itemConfig.HasValue)
			{
				ItemInfo value = itemConfig.Value;
				if (value.Parameters().TryGetValue(21, out var value2))
				{
					return (double?)CharacterSkillCdComponent.GetGroupSkillCdInfo(value2)?.CurRemainingCd - TimeUtil.Instance.TimeDeviation > 0.0;
				}
			}
		}
		return false;
	}

	public override (double, double) GetEquippedItemUsingBuffCd()
	{
		if (IsUseItem)
		{
			int currentEquipItemId = RouletteModel.Instance.CurrentEquipItemId;
			BuffItemModel instance = BuffItemModel.Instance;
			double buffItemRemainCdTime = instance.GetBuffItemRemainCdTime(currentEquipItemId);
			double buffItemTotalCdTime = instance.GetBuffItemTotalCdTime(currentEquipItemId);
			return (buffItemRemainCdTime, buffItemTotalCdTime);
		}
		return (0.0, 0.0);
	}

	public override (double, double) GetEquippedItemUsingSkillCd()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsUseItem && CharacterSkillCdComponent != null)
		{
			Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(RouletteModel.Instance.CurrentEquipItemId);
			if (itemConfig.HasValue)
			{
				ItemInfo value = itemConfig.Value;
				if (value.Parameters().TryGetValue(21, out var value2))
				{
					GroupSkillCdInfo groupSkillCdInfo = CharacterSkillCdComponent.GetGroupSkillCdInfo(value2);
					if (groupSkillCdInfo != null)
					{
						return (groupSkillCdInfo.CurRemainingCd, groupSkillCdInfo.CurMaxCd);
					}
				}
			}
		}
		return (0.0, 0.0);
	}

	public override int GetSkillId()
	{
		return ExploreSkillId;
	}

	public void SetExploreSkillId(int exploreSkillId)
	{
		bool exploreSkillChange = ExploreSkillId != exploreSkillId;
		ExploreSkillId = exploreSkillId;
		SetExploreSkillChange(exploreSkillChange);
		RefreshSkillTexturePath();
	}

	public override void RefreshSkillCd()
	{
		if (IsUseItem && !IsExploreAsFight && (IsEquippedItemBanReqUse() || IsSkillInItemUseCd()))
		{
			IsEnableInternal = false;
		}
		else
		{
			base.RefreshSkillCd();
		}
	}
}
