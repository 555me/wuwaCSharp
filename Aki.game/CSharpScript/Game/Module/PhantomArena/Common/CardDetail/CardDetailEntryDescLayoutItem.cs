using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailEntryDescLayoutItem : UiPanelBase
{
	private readonly GenericLayout<CardDetailEntryDescItem, int> EntryDescLayout;

	public CardDetailEntryDescLayoutItem(UUILayoutBase layout, UUIItem templateItem = null)
	{
		Func<CardDetailEntryDescItem> gridProxyCreateFunction = CreateEntryDescItem;
		AActor obj = ((templateItem != null) ? ((UActorComponent)templateItem).GetOwner() : null);
		EntryDescLayout = new GenericLayout<CardDetailEntryDescItem, int>(layout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
	}

	public void Refresh(IReadOnlyList<int> entryIdList)
	{
		EntryDescLayout.RefreshByData(entryIdList);
	}

	public void RefreshByCardConfig(PhantomBattleCard config)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		list.AddRange(config.GetEntryIdListBytes());
		Span<int> cardFactorIdBytes = config.GetCardFactorIdBytes();
		for (int i = 0; i < cardFactorIdBytes.Length; i++)
		{
			int factorConfigId = cardFactorIdBytes[i];
			PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(factorConfigId);
			int entryId = phantomBattleFactorConfig.EntryId;
			if (entryId > 0 && !list.Contains(entryId))
			{
				list.Add(entryId);
			}
		}
		Refresh(list);
	}

	private CardDetailEntryDescItem CreateEntryDescItem()
	{
		return new CardDetailEntryDescItem();
	}
}
