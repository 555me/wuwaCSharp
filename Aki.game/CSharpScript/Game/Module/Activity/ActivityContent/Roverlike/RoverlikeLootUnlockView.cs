using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLootUnlockView : UiViewBase
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int PnlHor = 1;

		public const int LootItem = 2;
	}

	private GenericLayout<RoverlikeLootItem, RoverlikeLootGainEntry>? LootLayout;

	private Action? OnClosed;

	private IRoverlikeLootUnlockViewOpenParam? Param => OpenParam as IRoverlikeLootUnlockViewOpenParam;

	public RoverlikeLootUnlockView(UiViewInfo info)
		: base(info)
	{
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
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		OnClosed = Param?.OnClosed;
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<RoverlikeLootItem> gridProxyCreateFunction = CreateLootItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LootLayout = new GenericLayout<RoverlikeLootItem, RoverlikeLootGainEntry>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshLootLayout();
	}

	protected override void OnBeforeDestroy()
	{
		Action? onClosed = OnClosed;
		OnClosed = null;
		onClosed?.Invoke();
	}

	private void RefreshLootLayout()
	{
		List<RoverlikeLootGainEntry> data = BuildLootDataList();
		LootLayout.RefreshByData(data, null, playGridAnim: true);
	}

	private List<RoverlikeLootGainEntry> BuildLootDataList()
	{
		List<RoverRogueGainEntry> obj = Param?.Loots ?? new List<RoverRogueGainEntry>();
		List<RoverlikeLootGainEntry> list = new List<RoverlikeLootGainEntry>();
		foreach (RoverRogueGainEntry item in obj)
		{
			RoverlikeLootGainEntry roverlikeLootGainEntry = new RoverlikeLootGainEntry(item);
			roverlikeLootGainEntry.Unlock = true;
			list.Add(roverlikeLootGainEntry);
		}
		return list;
	}

	private RoverlikeLootItem CreateLootItem()
	{
		return new RoverlikeLootItem();
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
