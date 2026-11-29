using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

internal class RoleTeachingSelectGrid(IReadOnlyDictionary<int, RoleTeachingData> teachingData) : LoopScrollMediumItemGrid<RoleDataBase>
{
	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		SetUseFixedAsync(bUseFixedAsync: true);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetRoleId(),
			SkinId = data.GetRoleSkinId(),
			BottomText = data.GetName()
		};
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		Apply(characterMediumItemGrid);
		bool isComplete = teachingData[data.GetRoleId()].IsComplete;
		RefreshComponent(typeof(MediumItemGridCompleteComponent), isComplete, isComplete);
		RefreshComponentVisible();
		RefreshComponentHierarchyIndex();
		SetSelected(isSelected, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}
}
