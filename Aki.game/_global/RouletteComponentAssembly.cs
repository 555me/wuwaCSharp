using System.Collections.Generic;

public class RouletteComponentAssembly : RouletteComponentBase
{
	protected RouletteAssemblyViewProxy ViewProxy;

	public void RegisterViewProxy(RouletteAssemblyViewProxy viewProxy)
	{
		ViewProxy = viewProxy;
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
		EGridBehavior? eGridBehavior = RouletteGridForbiddenSettings.CheckGridSpecialState(ERouletteViewType.Assembly, gridType, id);
		if (eGridBehavior.HasValue)
		{
			return eGridBehavior.Value;
		}
		return EGridBehavior.Normal;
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
		return ViewProxy.GetRouletteDataMap();
	}

	protected override int GetGridId(int index, ERouletteGridType gridType)
	{
		return ViewProxy.GetRouletteGridId(index, gridType);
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
