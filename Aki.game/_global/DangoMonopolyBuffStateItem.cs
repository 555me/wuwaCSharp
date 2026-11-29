using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class DangoMonopolyBuffStateItem : GridProxyAbstract<IDangoMonopolyRoundBuffData>
{
	private enum EChildType
	{
		ItemFinish,
		ItemUnFinish,
		SpriteActive,
		TxtNameActive,
		TxtNameUnActive,
		TextureIcon
	}

	private IDangoMonopolyRoundBuffData ItemData;

	public Action<IDangoMonopolyRoundBuffData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture))
		};
	}

	public override void Refresh(IDangoMonopolyRoundBuffData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(ItemData.IsActive);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!ItemData.IsActive);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(ItemData.IsActive);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.ShowTextNew(ItemData.PropertyDesc);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.ShowTextNew(ItemData.PropertyDesc);
		}
		SetTextureByPath(ItemData.DangoIcon, GetTexture(5));
	}
}
