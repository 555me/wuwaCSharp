using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopHotRoleGridItem : LoopScrollMediumItemGrid<RoleDevelopData>
{
	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(RoleDevelopData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RoleDevelopRoleBaseData developRoleData = data.GetDevelopRoleData();
		ForecastCharacterMediumItemGrid parameters = new ForecastCharacterMediumItemGrid
		{
			Data = data,
			IconPath = developRoleData.GetRoleIconPath(),
			BottomText = developRoleData.GetName(),
			RoleDevTag = data.GetHotRoleTag()
		};
		Apply(parameters);
	}

	public override object GetKey(RoleDevelopData data, int gridIndex)
	{
		return data.GetId();
	}
}
