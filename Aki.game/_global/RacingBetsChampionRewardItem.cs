using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsChampionRewardItem : UiPanelBase
{
	private class EComponent
	{
		public const int TipButton = 0;

		public const int ItemIcon = 1;

		public const int ItemCount = 2;
	}

	private int ItemId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickTipButton)) };
	}

	public void Refresh(int itemId)
	{
		ItemId = itemId;
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			SetItemIcon(texture, ItemId);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText("x1", true);
		}
	}

	private void OnClickTipButton()
	{
		if (ItemId > 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
	}
}
