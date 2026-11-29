using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksQTESectionItem : UiPanelBase
{
	private static class ESection
	{
		public const int PanelHighLight = 0;

		public const int TxtContent = 1;

		public const int FlavorLayout = 2;

		public const int FlavorItem = 3;
	}

	protected GenericLayout<DrinksQTESectionFlaovr, IQTEFlavorInfo>? Layout;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		Layout = new GenericLayout<DrinksQTESectionFlaovr, IQTEFlavorInfo>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateFlavor);
	}

	public void ApplyDrinkData(int drinkId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable drinkBase = DrinksConfig.Instance.GetDrinkBase(drinkId);
		List<IQTEFlavorInfo> list = new List<IQTEFlavorInfo>();
		DrinksDrinkBase value = drinkBase.Value;
		foreach (KeyValuePair<int, int> item2 in value.Flavor())
		{
			QTEFlavorInfo item = new QTEFlavorInfo
			{
				Type = (EDrinksFlavorType)item2.Key,
				Value = item2.Value
			};
			list.Add(item);
		}
		Layout.RefreshByData(list);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(1f);
		}
	}

	public void SetIsSelected(bool value)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(value ? 1f : 0.5f);
		}
		if (value)
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	private DrinksQTESectionFlaovr CreateFlavor()
	{
		return new DrinksQTESectionFlaovr();
	}
}
