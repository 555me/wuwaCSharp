using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.SceneGameplayPanel;

public class SceneGameplayTipGridMonster : SceneGameplayTipGrid
{
	protected override void OnRefreshItemGrid(CommonItemSmallItemGrid grid, int itemId, int itemCount, bool showGet = false)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(itemId);
		PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
		{
			Data = itemId
		};
		PhantomItem value = phantomItemById.Value;
		propSmallItemGrid.IconPath = value.Icon;
		PropSmallItemGrid parameters = propSmallItemGrid;
		grid.ApplyPropSmallItemGrid(parameters);
		grid.SetAllowClickBack(isAllow: false);
		UUIExtendToggle itemGridExtendToggle = grid.GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
		}
	}
}
