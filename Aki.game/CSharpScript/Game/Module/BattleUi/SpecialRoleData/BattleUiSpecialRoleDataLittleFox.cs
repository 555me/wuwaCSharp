using Aki.Config;

namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataLittleFox : BattleUiSpecialRoleDataBase
{
	private readonly int BlackWhiteStateTagId = GameplayTagDefine.EGameplayTagId["幻象.声骸角色.小狐狸.功能开关.黑白狐狸材质"];

	private string? BlackWhiteHeadIcon;

	public override void Init(BattleUiRoleData roleData)
	{
		base.Init(roleData);
		if (RoleData != null)
		{
			BlackWhiteHeadIcon = ConfigCommonParamById.GetStringConfig("BlackWhiteFoxHeadIcon");
			RoleData.ListenForTagSignificantChanged(BlackWhiteStateTagId, OnBlackWhiteTagChanged, checkExistImmediately: true);
		}
	}

	private void OnBlackWhiteTagChanged(int tagId, bool tagExist)
	{
		if (RoleData != null)
		{
			if (tagExist)
			{
				RoleData.SetOverrideRoleHeadIcon(BlackWhiteHeadIcon);
			}
			else
			{
				RoleData.SetOverrideRoleHeadIcon(null);
			}
		}
	}
}
