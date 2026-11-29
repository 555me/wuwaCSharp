namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataFuLuoLuo : BattleUiSpecialRoleDataBase
{
	protected override void OnInit()
	{
		if (RoleData != null)
		{
			RoleData.CheckEnergyTag = true;
			RoleData.ListenForTagSignificantChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1FuluoluoMd10011.状态标识.大招解禁"], OnEnergyTagChanged, checkExistImmediately: true);
		}
	}

	private void OnEnergyTagChanged(int tagId, bool tagExist)
	{
		RoleData?.SetHasEnergyTag(tagExist);
	}
}
