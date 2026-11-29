using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameTipsDiceSection : UiPanelBase
{
	private static class EComponents
	{
		public const int TxtBondsName = 0;

		public const int TxtBondNun = 1;

		public const int TxtSkill = 2;

		public const int PnlVert = 3;

		public const int UiItemDicePercentage = 4;

		public const int PnlBonds = 5;
	}

	private GenericLayout<DiceGameProbabilityItem, DiceGameProbability>? Probabilities;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
		Func<DiceGameProbabilityItem> gridProxyCreateFunction = () => new DiceGameProbabilityItem();
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		Probabilities = new GenericLayout<DiceGameProbabilityItem, DiceGameProbability>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal void Refresh(DiceGameTipsSuitData? suit, string description, IReadOnlyList<DiceGameProbability> probabilities)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(suit.HasValue);
		}
		if (suit.HasValue)
		{
			FColor color = FColor.FromHex(suit.Value.ColorHex);
			UUIText? text = GetText(0);
			UUIText text2 = GetText(1);
			if (text != null)
			{
				text.SetText(suit.Value.Name, true);
			}
			if (text != null)
			{
				((UUIItem)text).SetColor(color);
			}
			if (text2 != null)
			{
				text2.SetText(suit.Value.Count, true);
			}
			if (text2 != null)
			{
				((UUIItem)text2).SetColor(color);
			}
		}
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText(description, true);
		}
		Probabilities?.RefreshByData(probabilities);
	}
}
