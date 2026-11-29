using System;
using UnrealEngine;

internal class Formation3DTabItem : EditFormationTabItem
{
	private readonly Func<int, bool> IsCurrentTab;

	public Formation3DTabItem(Func<int, bool> isCurrentTab)
		: base(hasRedDot: false)
	{
		IsCurrentTab = isCurrentTab;
	}

	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		base.OnRefresh(data, isSelected, gridIndex);
		GetTabToggle().SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		ShowTeamBattleTips(IsCurrentTab(gridIndex + 1));
	}

	public override void OnSelected(bool fireEvent)
	{
		GetTabToggle().SetToggleStateForce((EToggleState)1, false, false, false);
		if (fireEvent)
		{
			SelectedCallBack(GridIndex);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		GetTabToggle().SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
