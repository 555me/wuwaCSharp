using CSharpScript.Game.Module.Common.MediumItemGrid;

public class RoleDevSelectionMediumItemGrid : LoopScrollMediumItemGrid<RoleDisplayModelBase>
{
	private int RoleId;

	protected override void OnRefresh(RoleDisplayModelBase data, bool isSelected, int gridIndex)
	{
		RoleId = data.Id;
		if (data.TypeTag == ERoleTypeTag.Forecast)
		{
			ForecastCharacterMediumItemGrid parameters = new ForecastCharacterMediumItemGrid
			{
				Data = data,
				BottomText = data.Name
			};
			Apply(parameters);
		}
		else
		{
			CharacterMediumItemGrid parameters2 = new CharacterMediumItemGrid
			{
				Data = data,
				ItemConfigId = data.Id,
				SkinId = data.SkinId,
				BottomText = data.Name,
				IsInTeam = false,
				ElementId = data.ElementId,
				IsTrialRoleVisible = data.IsTrial
			};
			Apply(parameters2);
		}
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
