using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class AdamFormationRoleGridItem : WeeklyRogueRoleGridItem
{
	public IReadOnlySet<int>? RecommendedRoleIdSet;

	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.GetDataId();
		int roleIndex = RoleSelectModel.Instance.GetRoleIndex(dataId);
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { data.GetLevelData().GetLevel() };
		characterMediumItemGrid.Index = ((roleIndex > 0) ? new int?(roleIndex) : ((int?)null));
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.IsDisable = false;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInCurrentGamePlay > -1) ? new int?(roleSkillBranchIndexInCurrentGamePlay) : ((int?)null));
		characterMediumItemGrid.IsRecommendBottomVisible = RecommendedRoleIdSet?.Contains(dataId) ?? false;
		characterMediumItemGrid.IsTrialBottomVisible = data.IsTrialRole();
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}
}
