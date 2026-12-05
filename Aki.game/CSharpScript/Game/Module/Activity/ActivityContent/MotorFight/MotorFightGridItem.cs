using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightGridItem : SyncGridProxyAbstract<MotorFightItemData>
{
	private class EComponents
	{
		public const int ItemBaseGrid = 0;
	}

	public MotorFightItemData? Data;

	public Func<int, bool> IsSelected = (int id) => false;

	private MotorFightGridMediumItemGrid? GridItem;

	public Action<MotorFightItemData> OnClickCb;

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
		GridItem = new MotorFightGridMediumItemGrid();
		GridItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
		GridItem.OnClickCallBack = OnClickCb;
	}

	public override void Refresh(MotorFightItemData data)
	{
		Data = data;
		GridItem?.Refresh(data);
		bool toggleState = IsSelected(data.Id);
		GridItem?.SetToggleState(toggleState);
	}

	public void SetToggleState(bool state)
	{
		GridItem?.SetToggleState(state);
	}
}
