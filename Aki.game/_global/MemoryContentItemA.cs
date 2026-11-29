using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MemoryContentItemA : GridProxyAbstract<IMemoryItemData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite))
		};
	}

	public override void Refresh(IMemoryItemData data, bool isSelected, int gridIndex)
	{
		UUISprite sprite = GetSprite(2);
		SetSpriteByPath(data.IconPath ?? "", sprite, setSize: false);
		GetText(1).ShowTextNew(data.Title);
		GetText(0).SetText(data.Content ?? "", true);
	}
}
