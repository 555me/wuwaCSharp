using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShipTowerMonsterWordInfoItem : GridProxyAbstract<ShipTowerMonsterWordInfoItemData>
{
	private static class EChildType
	{
		public const int ItemIconRoot = 0;

		public const int SpriteIcon = 1;

		public const int TxtDesc = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(ShipTowerMonsterWordInfoItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(ShipTowerMonsterWordInfoItemData data)
	{
		bool flag = !string.IsNullOrEmpty(data.IconPath);
		UUISprite sprite = GetSprite(1);
		UUIItem? item = GetItem(0);
		if (flag)
		{
			SetSpriteByPath(data.IconPath, sprite, setSize: false);
		}
		item.SetUIActive(flag);
		GetText(2).SetText(data.Desc, true);
	}
}
