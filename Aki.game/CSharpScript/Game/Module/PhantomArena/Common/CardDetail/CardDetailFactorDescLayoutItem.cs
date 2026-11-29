using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailFactorDescLayoutItem : UiPanelBase
{
	private readonly GenericLayout<CardDetailFactorDescItem, CardDetailFactorDescItemData> FactorDescLayout;

	public CardDetailFactorDescLayoutItem(UUILayoutBase layout, UUIItem templateItem = null)
	{
		Func<CardDetailFactorDescItem> gridProxyCreateFunction = CreateCardFactorDescItem;
		AActor obj = ((templateItem != null) ? ((UActorComponent)templateItem).GetOwner() : null);
		FactorDescLayout = new GenericLayout<CardDetailFactorDescItem, CardDetailFactorDescItemData>(layout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
	}

	public void Refresh(List<CardDetailFactorDescItemData> factorDataList)
	{
		FactorDescLayout.RefreshByData(factorDataList);
	}

	public void SetLayoutActive(bool active)
	{
		UUIItem? rootUiItem = FactorDescLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetUIActive(active);
		}
	}

	private CardDetailFactorDescItem CreateCardFactorDescItem()
	{
		return new CardDetailFactorDescItem();
	}

	public override UUIItem[] GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length <= 1)
		{
			return null;
		}
		int displayIndex = int.Parse(configParams[1]);
		UUIItem val = FactorDescLayout?.GetGridByDisplayIndex(displayIndex);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
