using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FurnitureShopGridItem : GridProxyAbstract<FurnitureShopGridItemProxy>
{
	private GameplayShopItem? PayShopItem;

	private FurnitureShopGridItemProxy? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		PayShopItem = new GameplayShopItem();
		PayShopItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
	}

	public override void Refresh(FurnitureShopGridItemProxy data, bool isSelected, int gridIndex)
	{
		Data = data;
		PayShopItem.RefreshByData(Data.FurnitureShopItemProxy);
		RefreshAtmosphereText();
	}

	public void RefreshAtmosphereText()
	{
		GetText(2).SetText(Data.AtmosphereText, true);
	}
}
