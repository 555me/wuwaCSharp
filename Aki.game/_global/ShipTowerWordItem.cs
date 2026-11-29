using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShipTowerWordItem : GridProxyAbstract<ShipTowerWordItemData>
{
	private static class EChildType
	{
		public const int SpriteBg = 0;

		public const int TxtName = 1;

		public const int SpriteIcon = 2;
	}

	private ShipTowerWordItemData ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite))
		};
	}

	public override void Refresh(ShipTowerWordItemData data, bool isSelected, int gridIndex)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		GetText(1).SetText(data.Title, true);
		if (!string.IsNullOrEmpty(data.TitleColor))
		{
			FColor color = FColor.FromHex(data.TitleColor);
			((UUIItem)GetText(1)).SetColor(color);
			((UUIItem)GetSprite(0)).SetColor(color);
		}
		SetSpriteByPath(data.IconPath, GetSprite(2), setSize: false);
	}
}
