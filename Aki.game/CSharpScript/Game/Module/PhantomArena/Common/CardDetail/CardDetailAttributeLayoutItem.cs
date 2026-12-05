using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailAttributeLayoutItem : UiPanelBase
{
	private readonly GenericLayout<CardDetailAttributeItem, CardDetailAttributeItemData> AttributeLayout;

	public CardDetailAttributeLayoutItem(UUILayoutBase layout, UUIItem templateItem = null)
	{
		Func<CardDetailAttributeItem> gridProxyCreateFunction = CreateCardDetailAttributeItem;
		AActor obj = ((templateItem != null) ? ((UActorComponent)templateItem).GetOwner() : null);
		AttributeLayout = new GenericLayout<CardDetailAttributeItem, CardDetailAttributeItemData>(layout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
	}

	public void Refresh(List<CardDetailAttributeItemData> dataList)
	{
		AttributeLayout.RefreshByData(dataList);
	}

	public void SetLayoutActive(bool active)
	{
		UUIItem? rootUiItem = AttributeLayout.GetRootUiItem();
		if (rootUiItem != null)
		{
			rootUiItem.SetUIActive(active);
		}
	}

	private CardDetailAttributeItem CreateCardDetailAttributeItem()
	{
		return new CardDetailAttributeItem();
	}
}
