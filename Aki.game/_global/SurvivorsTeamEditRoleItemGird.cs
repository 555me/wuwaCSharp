using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class SurvivorsTeamEditRoleItemGird : LoopScrollMediumItemGrid<SurvivorsRoleData>
{
	protected override void OnRefresh(SurvivorsRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetRoleId(),
			BottomText = data.GetName(),
			IsNewVisible = false,
			IsDisable = !data.IsUnLock,
			IsLockVisible = !data.IsUnLock,
			IconPath = data.IconPath,
			QualityId = data.QualityId
		};
		Apply(parameters);
		SetSelected(isSelected);
		RoleInfo roleConfig = data.GetRoleConfig();
		SetElement(roleConfig.ElementId);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}
}
