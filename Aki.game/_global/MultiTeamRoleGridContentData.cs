using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MultiTeamRoleGridContentData
{
	public bool ShowGridAnimation;

	public MultiTeamRoleData? Data;

	public int[] CurrentSelectedRoleList = new int[0];

	public bool IsSingleSelect;

	public Dictionary<int, int> CurrentSelectTagMap = new Dictionary<int, int>();

	public Action<MediumItemGridExtendCallback> OnToggleCallBack = (MediumItemGridExtendCallback _) =>
	{
	};

	public Func<object, bool, EToggleState, bool> CanExecuteChangeCallBack = (object data, bool isForceSelected, EToggleState state) => true;
}
