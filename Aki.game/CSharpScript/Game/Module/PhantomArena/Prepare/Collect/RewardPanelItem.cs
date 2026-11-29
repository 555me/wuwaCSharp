using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

internal class RewardPanelItem : GridProxyAbstract<RewardTuple>
{
	private static class EItemComponents
	{
		public const int ButtonItem = 0;
	}

	private RewardTuple RewardData;

	private CommonItemSmallItemGrid Grid;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	protected override void OnStart()
	{
		AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
		Grid = new CommonItemSmallItemGrid();
		Grid.Initialize(owner);
	}

	public override void Refresh(RewardTuple data, bool isSelected, int gridIndex)
	{
		RewardData = data;
		Grid.RefreshByConfigId(RewardData.Id, RewardData.Num);
		Grid.SetReceivedVisible(RewardData.Taken);
	}

	protected override void OnBeforeDestroy()
	{
		RewardData = null;
	}
}
