using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DrinksMenuFlavorTasteItem : UiPanelBase
{
	private static class EFlavor
	{
		public const int Icon = 0;

		public const int Txt = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(ITasteInfo? data)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
			return;
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetUIActive(true);
		}
		Nullable flavorType = DrinksConfig.Instance.GetFlavorType(data.Type);
		DrinksFlavorType value = flavorType.Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		string text;
		if (data.Value.Length == 1)
		{
			text = StringUtils.Format(data.Key, new string[1] { data.Value[0] });
		}
		else
		{
			text = ((data.Value.Length < 2) ? data.Key : StringUtils.Format(data.Key, new string[2]
			{
				data.Value[0],
				data.Value[1]
			}));
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}
}
