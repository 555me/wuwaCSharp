using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class WheelTowerBurnRoleGridContentData
{
	public bool ShowGridAnimation;

	public WheelTowerBurnRoleGroupData? Data;

	public int[] CurrentSelectedRoleList = new int[0];

	public Dictionary<int, int> CurrentSelectTagMap = new Dictionary<int, int>();

	public Action<MediumItemGridExtendCallback> OnToggleCallBack = (MediumItemGridExtendCallback _) =>
	{
	};

	public Func<object?, bool, EToggleState, bool> CanExecuteChangeCallBack = (object? _, bool _, EToggleState _) => true;
}
