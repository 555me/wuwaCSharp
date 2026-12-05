namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataLuoSeLa : BattleUiSpecialRoleDataBase
{
	private bool HasUltimateTag;

	private bool HasStrongTag;

	protected override void OnInit()
	{
		if (RoleData != null)
		{
			RoleData.CheckEnergyTag = true;
			RoleData.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1LuoselaMd10011.状态.大招解锁"], OnUltimateTagChanged, checkExistImmediately: true);
			RoleData.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1LuoselaMd10011.状态.强化状态"], OnStrongTagChanged, checkExistImmediately: true);
		}
	}

	private void OnUltimateTagChanged(int tagId, bool tagExist)
	{
		HasUltimateTag = tagExist;
		RefreshHasEnergyTag();
	}

	private void OnStrongTagChanged(int tagId, bool tagExist)
	{
		HasStrongTag = tagExist;
		RefreshHasEnergyTag();
	}

	private void RefreshHasEnergyTag()
	{
		RoleData.SetHasEnergyTag(HasUltimateTag && !HasStrongTag);
	}
}
