using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

internal class WheelTowerBurnRoleItemData
{
	public WheelTowerBurnRoleGridData? Data;

	public int[] CurrentSelectedRoleList = new int[0];

	public int CurrentTagBranchId = -1;

	public Action<MediumItemGridExtendCallback> OnToggleCallBack = (MediumItemGridExtendCallback _) =>
	{
	};

	public Func<object?, bool, EToggleState, bool> CanExecuteChangeCallBack = (object? _, bool _, EToggleState _) => true;
}
