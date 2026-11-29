using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FetterGroupIcon : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data);
		TrySetTextureByPath(fetterGroupById.FetterElementPath, GetTexture(2));
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(gridIndex != 0);
		}
	}
}
