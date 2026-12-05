namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataXinYueHu : BattleUiSpecialRoleDataBase
{
	private bool HasTag1;

	private bool HasTag2;

	protected override void OnInit()
	{
		if (RoleData != null)
		{
			RoleData.CheckEnergyTag = true;
			RoleData.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.技能ID.二阶段.大招.满能量"], OnEnergyTagChanged1, checkExistImmediately: true);
			RoleData.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XinMd10011.状态标记.一阶段大招可用"], OnEnergyTagChanged2, checkExistImmediately: true);
		}
	}

	private void OnEnergyTagChanged1(int tagId, bool tagExist)
	{
		HasTag1 = tagExist;
		RefreshHasEnergyTag();
	}

	private void OnEnergyTagChanged2(int tagId, bool tagExist)
	{
		HasTag2 = tagExist;
		RefreshHasEnergyTag();
	}

	private void RefreshHasEnergyTag()
	{
		RoleData?.SetHasEnergyTag(HasTag1 || HasTag2);
	}
}
