using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RewardPanelItem : GridProxyAbstract<DailyActivityDefine.RewardTuple>
{
	private enum EItemComponent
	{
		ButtonItem
	}

	private DailyActivityDefine.RewardTuple? RewardData;

	private CommonItemSmallItemGrid? Grid;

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

	public override void Refresh(DailyActivityDefine.RewardTuple data, bool isSelected, int gridIndex)
	{
		RewardData = data;
		Grid.RefreshByConfigId(RewardData.Id, RewardData.Num, null, RewardData.Received, RewardData.IsDoubleRewardVisible);
	}

	protected override void OnBeforeDestroy()
	{
		RewardData = null;
	}
}
