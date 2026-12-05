using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ReputationTips : UiViewBase
{
	private enum EReputationTips
	{
		DailyTask,
		WorldEvent
	}

	private ReputationTipsItem? DailyTask;

	private IntPair[]? ItemList;

	public ReputationTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		ItemList = (IntPair[])OpenParam;
	}

	protected override void OnStart()
	{
		DailyTask = new ReputationTipsItem(GetItem(0));
		GetItem(1).SetUIActive(false);
	}

	protected override void OnAfterShow()
	{
		DailyTask.UpdateItem(ItemList[0].Item1, ItemList[0].Item2);
	}

	protected override void OnBeforeDestroy()
	{
		DailyTask.Destroy();
		DailyTask = null;
	}
}
