using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components;

internal class GotItem : UiPanelBase
{
	private UUIItem? PnlGotItem;

	private UUIText? TxtItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TxtItem = GetText(0);
		PnlGotItem = GetItem(1);
		UUIItem? pnlGotItem = PnlGotItem;
		if (pnlGotItem != null)
		{
			pnlGotItem.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
	}

	public void SetIndexText(int index)
	{
		UUIText? txtItem = TxtItem;
		if (txtItem != null)
		{
			txtItem.SetText((index < 10) ? ("0" + index) : index.ToString(), true);
		}
	}

	public void RefreshGotState(bool isGot, bool animBanned = false)
	{
		UUIItem? pnlGotItem = PnlGotItem;
		if (((pnlGotItem == null || !pnlGotItem.IsUIActiveSelf()) & isGot) && !animBanned)
		{
			LevelSequencePlayer?.PlaySequencePurely("Start");
		}
		UUIItem? pnlGotItem2 = PnlGotItem;
		if (pnlGotItem2 != null)
		{
			pnlGotItem2.SetUIActive(isGot);
		}
	}
}
