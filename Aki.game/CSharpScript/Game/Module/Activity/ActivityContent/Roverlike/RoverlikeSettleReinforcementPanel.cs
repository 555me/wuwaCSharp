using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeSettleReinforcementPanel : UiPanelBase, IRoverlikeSettleSelectablePanel
{
	private class EComponents
	{
		public const int TxtNum = 0;

		public const int LayoutReinforcement = 1;

		public const int ReinforcementItem = 2;

		public const int ItemEmpty = 3;
	}

	private GenericLayout<RoverlikeEntrySmallGridItem, IRoverlikeEntrySmallGridData>? ReinforcementLayout;

	private Action<int, int>? OnItemClick;

	public void BindOnItemClick(Action<int, int> callback)
	{
		OnItemClick = callback;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIGridLayout? gridLayout = GetGridLayout(1);
		Func<RoverlikeEntrySmallGridItem> gridProxyCreateFunction = CreateReinforcementItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ReinforcementLayout = new GenericLayout<RoverlikeEntrySmallGridItem, IRoverlikeEntrySmallGridData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void Refresh(List<int> configIdList)
	{
		GetText(0).SetText(configIdList.Count.ToString(), true);
		List<IRoverlikeEntrySmallGridData> list = new List<IRoverlikeEntrySmallGridData>();
		foreach (int configId in configIdList)
		{
			RoverlikeEntrySmallGridData item = new RoverlikeEntrySmallGridData
			{
				ConfigId = configId,
				Type = (RoverRogueGainDataType)2
			};
			list.Add(item);
		}
		bool flag = list.Count > 0;
		ReinforcementLayout?.SetActive(flag);
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (flag)
		{
			ReinforcementLayout.RefreshByData(list, null, playGridAnim: true);
		}
	}

	public void SelectByKey(int key)
	{
		ReinforcementLayout?.SelectGridProxyByKey(key);
	}

	public void ClearSelect()
	{
		ReinforcementLayout?.DeselectCurrentGridProxy();
	}

	private RoverlikeEntrySmallGridItem CreateReinforcementItem()
	{
		RoverlikeEntrySmallGridItem roverlikeEntrySmallGridItem = new RoverlikeEntrySmallGridItem();
		roverlikeEntrySmallGridItem.BindOnItemClick(OnGridItemClick);
		return roverlikeEntrySmallGridItem;
	}

	private void OnGridItemClick(IRoverlikeEntrySmallGridData data, int key)
	{
		OnItemClick?.Invoke(data.ConfigId, key);
	}
}
