using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

internal class RoleGridContentData
{
	public MultiTeamRoleGridData? Data;

	public int[] CurrentSelectedRoleList = new int[0];

	public bool IsSingleSelect;

	public int CurrentTagBranchId = -1;

	public Action<MediumItemGridExtendCallback> OnToggleCallBack = (MediumItemGridExtendCallback _) =>
	{
	};

	public Func<object?, bool, EToggleState, bool> CanExecuteChangeCallBack = (object? data, bool isForceSelected, EToggleState state) => true;
}
