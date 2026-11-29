using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

internal class RoverlikeLootStarLayout : UiPanelBase
{
	private class ERoverlikeLootStarLayout
	{
		public const int StarLayout = 0;

		public const int StarItem = 1;
	}

	private GenericLayout<RoverlikeLootStarItem, bool>? StarGrid;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		Func<RoverlikeLootStarItem> gridProxyCreateFunction = CreateStarItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		StarGrid = new GenericLayout<RoverlikeLootStarItem, bool>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	protected override void OnBeforeDestroy()
	{
		StarGrid = null;
	}

	public void SetVisible(bool visible)
	{
		SetUiActive(visible);
	}

	public void SetStars(int level, int maxLevel)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < maxLevel; i++)
		{
			list.Add(i < level);
		}
		StarGrid?.RefreshByData(list);
	}

	private RoverlikeLootStarItem CreateStarItem()
	{
		return new RoverlikeLootStarItem();
	}
}
