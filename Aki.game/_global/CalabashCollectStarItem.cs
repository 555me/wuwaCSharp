using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CalabashCollectStarItem : GridProxyAbstract<bool>
{
	private enum EComponent
	{
		UnlockItem
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	public override void Refresh(bool isUnlock, bool isSelected, int gridIndex)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(isUnlock);
		}
	}
}
