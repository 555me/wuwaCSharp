using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseRecyclePriceItem : UiPanelBase
{
	private static class EDefine
	{
		public const int Icon = 0;

		public const int Value = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public void UpdatePrice(int recyclePrice)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"+{recyclePrice}", true);
		}
	}
}
