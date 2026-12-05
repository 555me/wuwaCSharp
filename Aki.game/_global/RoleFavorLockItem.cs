using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleFavorLockItem : GridProxyAbstract<RoleFavorLockItemData>
{
	private enum ERoleFavorLockItemDefine
	{
		UnLockItem,
		LockItem,
		UnLockDescText,
		LockDescText
	}

	private RoleFavorLockItemData? RoleFavorLockItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	public override void Refresh(RoleFavorLockItemData roleFavorLockItemData, bool isSelected, int gridIndex)
	{
		RoleFavorLockItemData = roleFavorLockItemData;
		RefreshView();
	}

	private void RefreshView()
	{
		if (RoleFavorLockItemData != null)
		{
			string desc = RoleFavorLockItemData.Desc;
			bool isLock = RoleFavorLockItemData.IsLock;
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(desc, true);
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(desc, true);
			}
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(isLock);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(!isLock);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		RoleFavorLockItemData = null;
	}
}
