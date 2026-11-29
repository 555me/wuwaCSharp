using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;

public class WheelTowerRecommendRoleGridItem : LoopScrollMediumItemGrid<RoleDataWithBranch>
{
	protected override void OnRefresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		int num = data.RoleId;
		if (RoleModel.Instance.IsMainRole(data.RoleId))
		{
			MainRoleConfig value = RoleModel.Instance.GetCorrectMainRoleConfig(data.RoleId).Value;
			num = value.Id;
		}
		bool flag = RoleModel.Instance.IsHasRole(num);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
		if (roleConfig.HasValue)
		{
			CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
			{
				ItemConfigId = num
			};
			RoleInfo value2 = roleConfig.Value;
			characterMediumItemGrid.SkinId = value2.SkinId;
			value2 = roleConfig.Value;
			characterMediumItemGrid.BottomTextId = value2.Name;
			value2 = roleConfig.Value;
			characterMediumItemGrid.ElementId = value2.ElementId;
			characterMediumItemGrid.IsDisable = !flag;
			characterMediumItemGrid.SkillBranchIndex = ((data.SkillBranchIndex > -1) ? new int?(data.SkillBranchIndex) : ((int?)null));
			CharacterMediumItemGrid parameters = characterMediumItemGrid;
			SetUseFixedAsync(bUseFixedAsync: true);
			Apply(parameters);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}
}
