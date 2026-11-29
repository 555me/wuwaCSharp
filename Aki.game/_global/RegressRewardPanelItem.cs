using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RegressRewardPanelItem : GridProxyAbstract<RegressRewardTuple>
{
	private class ERegressRewardPanelItem
	{
		public const int ButtonItem = 0;
	}

	private CommonItemSmallItemGrid? Grid;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
		Grid = new CommonItemSmallItemGrid();
		Grid.Initialize(owner);
	}

	public override void Refresh(RegressRewardTuple data, bool isSelected, int gridIndex)
	{
		Grid.RefreshByConfigId(data.Id, data.Num);
		Grid.SetReceivedVisible(data.Received);
	}

	protected override void OnBeforeDestroy()
	{
		Grid = null;
	}
}
