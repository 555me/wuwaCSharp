using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameSettlementCoreBadgeItem : UiPanelBase
{
	private enum EComponents
	{
		InspectButton,
		IconTexture,
		IconPoint
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
		GetItem(2).SetUIActive(false);
	}

	internal void Refresh(int coreBadgeId, int level = 0)
	{
		SetUiActive(coreBadgeId > 0);
		if (coreBadgeId > 0)
		{
			string itemIcon = DiceGamePresentationConfig.GetItemIcon(coreBadgeId, level);
			UUITexture texture = GetTexture(1);
			bool flag = DiceGamePresentationConfig.IsValidAssetPath(itemIcon);
			((UUIItem)texture).SetUIActive(flag);
			if (flag)
			{
				SetTextureByPath(itemIcon, texture);
			}
		}
	}
}
