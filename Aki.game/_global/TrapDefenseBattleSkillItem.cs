using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi.Views;
using UnrealEngine;

public class TrapDefenseBattleSkillItem : BattleSkillItem
{
	private bool IsBanLongPress;

	public void RefreshTrapDefenseSkillCoolDown()
	{
		int? followerProxyId = TowerDefensePlayerController.GetFollowerProxyId();
		if (followerProxyId.HasValue)
		{
			float followerSkillRemainCD = TowerDefensePlayerController.GetFollowerSkillRemainCD(followerProxyId.Value);
			if (followerSkillRemainCD > 0f)
			{
				PlaySkillCd(followerSkillRemainCD, TowerDefensePlayerController.GetFollowerSkillCD(followerProxyId.Value));
			}
		}
	}

	protected override bool IsNeedLongPress()
	{
		if (IsBanLongPress)
		{
			return false;
		}
		return SkillButtonData.GetIsLongPressControlCamera().Value;
	}

	public override void RefreshSkillName()
	{
		string skillIconName = SkillButtonData.GetSkillIconName();
		if (!StringUtils.IsBlank(skillIconName) && Info.Instance.IsInTouch())
		{
			LguiUtil.Instance.SetLocalTextNew(SkillNameText, skillIconName);
			((UUIItem)SkillNameText).SetUIActive(true);
		}
		else
		{
			((UUIItem)SkillNameText).SetUIActive(false);
		}
	}

	public void SetIsBanLongPress(bool isBanLongPress)
	{
		IsBanLongPress = isBanLongPress;
	}
}
