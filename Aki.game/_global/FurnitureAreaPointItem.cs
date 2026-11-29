using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FurnitureAreaPointItem : GridProxyAbstract<bool>
{
	private bool IsSelected;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIExtendToggle)) };
	}

	public override void Refresh(bool isSelected, bool isSelected2, int gridIndex)
	{
		IsSelected = isSelected;
		RefreshItemToggle();
	}

	public void RefreshItemToggle()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(IsSelected ? 1 : 0), false, false, false);
	}
}
