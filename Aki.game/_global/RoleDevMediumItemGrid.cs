using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class RoleDevMediumItemGrid : LoopScrollMediumItemGrid<RoleDataBase>
{
	private int RoleId;

	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		int num = (RoleId = data.GetDataId());
		bool value = SceneTeamModel.Instance.GetTeamItem(num, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		}) != null;
		bool value2 = RoleDevModel.Instance.DevTargetRoleId == num;
		RoleInfo roleConfig;
		CharacterMediumItemGrid parameters;
		if (RoleModel.Instance.IsRoleOwned(num))
		{
			CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
			characterMediumItemGrid.Data = data;
			characterMediumItemGrid.ItemConfigId = data.GetRoleId();
			characterMediumItemGrid.SkinId = data.GetRoleSkinId();
			characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
			characterMediumItemGrid.BottomTextParameter = new object[1] { data.GetLevelData().GetLevel() };
			characterMediumItemGrid.IsInTeam = value;
			characterMediumItemGrid.IsRoleDevelopTagMark = value2;
			roleConfig = data.GetRoleConfig();
			characterMediumItemGrid.ElementId = roleConfig.ElementId;
			characterMediumItemGrid.IsTrialRoleVisible = false;
			parameters = characterMediumItemGrid;
		}
		else
		{
			RoleInfo roleConfig2 = data.GetRoleConfig();
			CharacterMediumItemGrid characterMediumItemGrid2 = new CharacterMediumItemGrid
			{
				Data = data,
				ItemConfigId = data.GetRoleId(),
				SkinId = data.GetRoleSkinId(),
				BottomText = ConfigMultiTextLang.GetLocalTextNew(roleConfig2.Name, (string)null),
				IsInTeam = value
			};
			roleConfig = data.GetRoleConfig();
			characterMediumItemGrid2.ElementId = roleConfig.ElementId;
			characterMediumItemGrid2.IsTrialRoleVisible = false;
			characterMediumItemGrid2.IsShowLock = true;
			characterMediumItemGrid2.IsDisable = true;
			parameters = characterMediumItemGrid2;
		}
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	public object GetKey()
	{
		return RoleId;
	}
}
