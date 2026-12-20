using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameTipsPathLink : UiPanelBase
{
	private static class EComponents
	{
		public const int PnlLink = 0;

		public const int PnlBtnLink = 1;
	}

	private GenericLayout<DiceGameTipsPathLinkButton, DiceGameTipsPathLinkData>? Buttons;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
		Func<DiceGameTipsPathLinkButton> gridProxyCreateFunction = () => new DiceGameTipsPathLinkButton();
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Buttons = new GenericLayout<DiceGameTipsPathLinkButton, DiceGameTipsPathLinkData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	internal void Refresh(IReadOnlyList<DiceGameTipsPathLinkData> links)
	{
		Buttons?.RefreshByData(links);
	}
}
