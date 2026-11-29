using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueRoleSelectionItemGrid : LoopScrollMediumItemGrid<RoleDataBase>
{
	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.GetDataId();
		bool value = SceneTeamModel.Instance.GetTeamItem(dataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId
		}) != null;
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.ItemConfigId = data.GetRoleId();
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { data.GetLevelData().GetLevel() };
		characterMediumItemGrid.IsInTeam = value;
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.IsTrialRoleVisible = data.IsTrialRole();
		characterMediumItemGrid.IsNewVisible = data.GetIsNew();
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
		SetNewVisible(false);
		if (Data is RoleDataBase roleDataBase)
		{
			roleDataBase.TryRemoveNewFlag();
		}
	}

	public void SetAddLevelComponent(int addLevel, int maxLevel, bool isShow)
	{
		int num = Math.Max((Data as RoleDataBase).GetLevelData().GetLevel(), addLevel);
		ItemGridComponent component = RefreshComponent(typeof(RogueAddLevelComponent), true, num);
		SetComponentVisible(component, isShow);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}
}
