using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureExchangeShopItem : UiPanelBase
{
	private FurnitureShopExchangeItemProxy ShopItemProxy = new FurnitureShopExchangeItemProxy();

	private GameplayShopItem? PayShopItem;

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

	public void RefreshByData(FurnitureShopExchangeItemProxy data)
	{
		ShopItemProxy = data;
		PayShopItem.RefreshByData(ShopItemProxy.FurnitureShopItemProxy);
		RefreshAtmosphereText();
	}

	public void RefreshAtmosphereText()
	{
		GetText(2).SetText(ShopItemProxy.AtmosphereText, true);
	}
}
