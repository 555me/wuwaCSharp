using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopTabItemData : MultiTemplateGridDataBase<RoleDevelopTabItemCellData, RoleDevelopTabItem>
{
	private Action<int, UUIExtendToggle> ToggleFunc;

	private Func<int, bool> CanToggleChange;

	public RoleDevelopTabItemData(RoleDevelopTabItemCellData data, Action<int, UUIExtendToggle> toggleFunc, Func<int, bool> canToggleChange)
	{
		Data = data;
		ToggleFunc = toggleFunc;
		CanToggleChange = canToggleChange;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override RoleDevelopTabItem CreateProxy()
	{
		RoleDevelopTabItem roleDevelopTabItem = new RoleDevelopTabItem();
		roleDevelopTabItem.BindOnToggleFunc(ToggleFunc);
		roleDevelopTabItem.BindCanToggleExecuteChange(CanToggleChange);
		return roleDevelopTabItem;
	}
}
