using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Game.Module.Roulette.Data;
using UnrealEngine;

namespace Aki.Game.Module.Roulette.RouletteComponent;

public class RouletteComponentMechaFreeStuntAssembly : RouletteComponentBase
{
	protected RouletteListDataStunt Data;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void BindData(RouletteListDataStunt data)
	{
		Data = data;
	}

	protected override bool IsCurrentEquippedId(RouletteData gridData)
	{
		return false;
	}

	protected override void GamepadReturnEmptyGrid()
	{
		IsEmptyChoose = false;
	}

	protected override EGridBehavior JudgeGridStateByData(int id, ERouletteGridType gridType)
	{
		if (id == 0)
		{
			return EGridBehavior.CanAdd;
		}
		return RouletteGridForbiddenSettings.CheckGridSpecialState(ERouletteViewType.Assembly, gridType, id) ?? EGridBehavior.Normal;
	}

	protected override void SetCurrentToggleState(bool bSelect)
	{
		GetCurrentGrid()?.SetGridToggleNavigation(bSelect);
	}

	protected override void InitGridEvent(RouletteGridBase grid)
	{
		base.InitGridEvent(grid);
		grid.SetGridToggleChangeEvent();
	}

	protected override RouletteData GridDataDecorator(RouletteData data)
	{
		data.State = JudgeGridStateByData(data.Id, data.GridType);
		data.ShowIndex = true;
		data.ShowRedDot = false;
		return data;
	}

	protected override List<(List<int>, ERouletteComponentNode, ERouletteGridType)>? GetRouletteInfoMap()
	{
		return Data.GetRouletteDataMap();
	}

	protected override int GetGridId(int index, ERouletteGridType gridType)
	{
		return Data.GetRouletteGridId(index, gridType, useDisplay: false).GetValueOrDefault();
	}

	public RouletteGridBase? GetGridByValidId(int id)
	{
		if (id == 0)
		{
			return null;
		}
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			if (rouletteGrid.Data.Id == id)
			{
				return rouletteGrid;
			}
		}
		return null;
	}

	public RouletteGridBase? GetGridByType(ERouletteGridType gridType)
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			if (rouletteGrid.Data.GridType == gridType)
			{
				return rouletteGrid;
			}
		}
		return null;
	}

	public void SetCurrentGridByData(RouletteData data)
	{
		CurrentGridIndex = data.GridIndex;
		RefreshRouletteComponent();
	}

	public void RefreshCurrentGridData(RouletteData data)
	{
		GridDataDecorator(data);
		GetCurrentGrid()?.RefreshGrid(data);
		RefreshRouletteComponent();
	}

	public void DeactivateGridToggleChangeEvent()
	{
		foreach (RouletteGridBase rouletteGrid in RouletteGridList)
		{
			rouletteGrid.RemoveGridToggleChangeEvent();
		}
	}

	public RouletteGridBase? GetGridByIndex(int index)
	{
		if (index < 0 || index >= RouletteGridList.Count)
		{
			return null;
		}
		return RouletteGridList[index];
	}
}
