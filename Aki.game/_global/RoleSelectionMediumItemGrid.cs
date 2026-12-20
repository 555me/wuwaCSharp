using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class RoleSelectionMediumItemGrid : LoopScrollMediumItemGrid<RoleDataBase>
{
	private bool NeedShowTrial;

	public void SetNeedShowTrial(bool state)
	{
		NeedShowTrial = state;
	}

	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		int dataId = data.GetDataId();
		bool value = SceneTeamModel.Instance.GetTeamItem(dataId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			IncludeMecha = false
		}) != null;
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.ItemConfigId = data.GetDataId();
		characterMediumItemGrid.SkinId = data.GetRoleSkinId();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { data.GetLevelData().GetLevel() };
		characterMediumItemGrid.IsInTeam = value;
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.IsTrialRoleVisible = data.IsTrialRole() && NeedShowTrial;
		characterMediumItemGrid.IsNewVisible = data.GetIsNew();
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		SetUseFixedAsync(bUseFixedAsync: true);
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

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}
}
