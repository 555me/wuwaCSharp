using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryGamepadInteractController
{
	public List<HonamiStoryBackpackPanelBase> PanelBaseList = new List<HonamiStoryBackpackPanelBase>();

	private readonly HonamiStoryInteractOperateAgent OperateAgent = new HonamiStoryInteractOperateAgent();

	private int CacheBackpackWidth = -1;

	private int CacheDragItemPosition = -1;

	private HonamiStoryGamepadLogicController? Logic => HonamiStoryModel.Instance.GetGamepadLogic();

	public void RegisterPanel(HonamiStoryBackpackPanelBase panel)
	{
		PanelBaseList.Add(panel);
	}

	public void ClearPanel()
	{
		PanelBaseList.Clear();
	}

	public bool CheckOverflowByLeftOrRight(int position, HonamiStoryGridItemBase item, int backpackWidth, int offset)
	{
		int num = position % backpackWidth;
		int num2 = 0;
		HonamiStoryItemDataBase data = item.GetData();
		if (data != null)
		{
			num2 = data.GetGridWidth();
		}
		bool flag = num + (num2 - 1) + offset > backpackWidth;
		return (num + offset < 0) | flag;
	}

	public bool HasFallingPile()
	{
		return PanelBaseList.Count > 2;
	}

	private HonamiStoryBackpackData? GetBackpackData(int backpackType)
	{
		if (HonamiStoryDefine.Instance.HonamiBackpackTypeMap.TryGetValue((EHonamiStoryBackpackType)backpackType, out var value))
		{
			return HonamiStoryModel.Instance.GetBackPackData((int)value);
		}
		return null;
	}

	public int GetBackpackCapacity(int backpackType)
	{
		int result = 0;
		HonamiStoryBackpackData backpackData = GetBackpackData(backpackType);
		if (backpackData != null)
		{
			result = backpackData.GetCapacity();
		}
		return result;
	}

	public int GetBackpackWidth(int backpackType)
	{
		int result = 0;
		HonamiStoryBackpackData backpackData = GetBackpackData(backpackType);
		if (backpackData != null)
		{
			result = backpackData.GetWidthCount();
		}
		return result;
	}

	private int GetColumn(int startPosition, int backpackWidth)
	{
		return startPosition / backpackWidth;
	}

	private int GetRow(int startPosition, int backpackWidth)
	{
		return startPosition % backpackWidth;
	}

	private int GetGridCenterPositionByParam(int startPosition, int itemWidth, int itemHeight, int backpackWidth)
	{
		int row = GetRow(startPosition, backpackWidth);
		int column = GetColumn(startPosition, backpackWidth);
		int num = 0;
		int num2 = 0;
		if (itemWidth == 1 && itemHeight == 1)
		{
			num = row;
			num2 = column;
		}
		else if (itemWidth % 2 == 1 && itemHeight % 2 == 1)
		{
			int num3 = itemHeight / 2;
			int num4 = itemWidth / 2;
			num = row + num3;
			num2 = column + num4;
		}
		else if (itemWidth % 2 == 0 && itemHeight % 2 == 0)
		{
			num = row + itemHeight - 1;
			num2 = column + itemWidth - 1;
		}
		else if (itemWidth % 2 == 1 && itemHeight % 2 == 0)
		{
			int num5 = itemWidth / 2;
			num = row + itemHeight - 1;
			num2 = column + num5;
		}
		else if (itemWidth % 2 == 0 && itemHeight % 2 == 1)
		{
			int num6 = itemHeight / 2;
			num = row + num6;
			num2 = column + itemWidth - 1;
		}
		else
		{
			num = row;
			num2 = column;
		}
		return num2 * backpackWidth + num;
	}

	private int GetGridCenterPosition(HonamiStoryGridItemBase item, int backpackWidth)
	{
		int startPosition = 0;
		int itemWidth = 0;
		int itemHeight = 0;
		HonamiStoryItemDataBase data = item.GetData();
		if (data != null)
		{
			startPosition = data.GetPosition();
			itemWidth = data.GetGridWidth();
			itemHeight = data.GetGridHeight();
		}
		return GetGridCenterPositionByParam(startPosition, itemWidth, itemHeight, backpackWidth);
	}

	public List<HonamiStoryGridItemBase> GetGridItemListByBackpackType(int backpackType)
	{
		List<HonamiStoryGridItemBase> result = new List<HonamiStoryGridItemBase>();
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == backpackType)
			{
				result = panelBase.GetCurrentGridListGamepad();
				break;
			}
		}
		return result;
	}

	public HonamiStoryGridItemBase? GetGridItemByPosition(int position, int backpackType)
	{
		foreach (HonamiStoryGridItemBase item in GetGridItemListByBackpackType(backpackType))
		{
			HonamiStoryItemDataBase data = item.GetData();
			if (data != null)
			{
				if (data.GetPosition() == position || data.GetGridFillPositionList().Contains(position))
				{
					return item;
				}
			}
			else if (item.GetEmptyPosition() == position)
			{
				return item;
			}
		}
		return null;
	}

	public HonamiStoryBackpackPanelBase? GetPanelByBackpackType(int backpackType)
	{
		HonamiStoryBackpackPanelBase result = null;
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == backpackType)
			{
				result = panelBase;
				break;
			}
		}
		return result;
	}

	public HonamiStoryBackpackPanelBase? GetPanelByGridItem(HonamiStoryGridItemBase gridItem)
	{
		HonamiStoryBackpackPanelBase result = null;
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			foreach (HonamiStoryGridItemBase item in panelBase.GetCurrentGridListGamepad())
			{
				if (item == gridItem)
				{
					result = panelBase;
					break;
				}
			}
		}
		return result;
	}

	public int GetPanelIndexByGridItem(HonamiStoryGridItemBase gridItem)
	{
		int result = 0;
		HonamiStoryBackpackPanelBase panelByGridItem = GetPanelByGridItem(gridItem);
		if (panelByGridItem != null)
		{
			switch ((EHonamiStoryBackpackType)panelByGridItem.GetBackpackType())
			{
			case EHonamiStoryBackpackType.Player:
				result = 1;
				break;
			case EHonamiStoryBackpackType.Inventory:
			case EHonamiStoryBackpackType.Backpack:
				result = 2;
				break;
			case EHonamiStoryBackpackType.PickUpBox:
				result = 3;
				break;
			}
		}
		return result;
	}

	public int GetEquipIndexByGridItem(HonamiStoryGridItemBase gridItem)
	{
		HonamiStoryBackpackPanelBase honamiStoryBackpackPanelBase = null;
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == 3)
			{
				honamiStoryBackpackPanelBase = panelBase;
				break;
			}
		}
		int num = 0;
		if (honamiStoryBackpackPanelBase != null)
		{
			using List<HonamiStoryGridItemBase>.Enumerator enumerator2 = honamiStoryBackpackPanelBase.GetCurrentGridListGamepad().GetEnumerator();
			while (enumerator2.MoveNext() && enumerator2.Current != gridItem)
			{
				num++;
			}
		}
		return num;
	}

	public void OnPickUp(HonamiStoryGridItemBase item)
	{
		HonamiStoryBackpackPanelBase panelByGridItem = GetPanelByGridItem(item);
		if (panelByGridItem != null)
		{
			int backpackType = panelByGridItem.GetBackpackType();
			if (backpackType == 0 || backpackType == 2 || backpackType == 1)
			{
				CacheBackpackWidth = GetBackpackWidth(panelByGridItem.GetBackpackType());
				CacheDragItemPosition = GetGridCenterPosition(item, CacheBackpackWidth);
			}
		}
		OperateAgent.Clear();
		OperateAgent.BaseWidth = 0f;
		OperateAgent.BaseHeight = 0f;
		OperateAgent.StartOperateBackpack = panelByGridItem;
		OperateAgent.OperateData = item.GetData();
		OnMove(item);
	}

	public void OnMove(HonamiStoryGridItemBase item)
	{
		HonamiStoryBackpackPanelBase panelByGridItem = GetPanelByGridItem(item);
		if (panelByGridItem == null)
		{
			OperateAgent.TargetOperateBackpack?.OnHoverEnd();
			OperateAgent.TargetOperateBackpack = null;
			OperateAgent.TargetPosition = -1;
		}
		else if (OperateAgent.TargetOperateBackpack != panelByGridItem)
		{
			OperateAgent.TargetOperateBackpack?.OnHoverEnd();
			OperateAgent.TargetOperateBackpack = panelByGridItem;
			OperateAgent.TargetOperateBackpack?.OnHoverGamepad(item, CacheDragItemPosition, OperateAgent);
		}
		else
		{
			OperateAgent.TargetOperateBackpack.OnHoverGamepad(item, CacheDragItemPosition, OperateAgent);
		}
	}

	public void OnPutDown(HonamiStoryGridItemBase item)
	{
		ExecuteOperate(item);
		if (OperateAgent.TargetOperateBackpack != null)
		{
			OperateAgent.TargetOperateBackpack.OnHoverEnd();
		}
	}

	private void ExecuteOperate(HonamiStoryGridItemBase item)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (OperateAgent.TargetOperateBackpack == null || OperateAgent.StartOperateBackpack == null)
		{
			return;
		}
		List<HonamiStoryBagUpdateContext> list = new List<HonamiStoryBagUpdateContext>();
		if (OperateAgent.TargetOperateBackpack == OperateAgent.StartOperateBackpack)
		{
			HonamiStoryBagUpdateContext updateInfoInSameBackpackGamepad = OperateAgent.TargetOperateBackpack.GetUpdateInfoInSameBackpackGamepad(item, OperateAgent.OperateData);
			if (updateInfoInSameBackpackGamepad == null)
			{
				Logic.Reset();
				return;
			}
			list.Add(updateInfoInSameBackpackGamepad);
		}
		else
		{
			HashSet<HonamiStoryItemDataBase> exchangeItemSetGamepad = OperateAgent.TargetOperateBackpack.GetExchangeItemSetGamepad(item, OperateAgent.OperateData);
			if (exchangeItemSetGamepad == null)
			{
				Logic.Reset();
				return;
			}
			HonamiStoryBagUpdateContext updateInfoInReceiveBackpackGamepad = OperateAgent.TargetOperateBackpack.GetUpdateInfoInReceiveBackpackGamepad(item, OperateAgent.OperateData, exchangeItemSetGamepad);
			if (updateInfoInReceiveBackpackGamepad == null)
			{
				Logic.Reset();
				return;
			}
			list.Add(updateInfoInReceiveBackpackGamepad);
			HonamiStoryBagUpdateContext updateInfoInSendBackpackGamepad = OperateAgent.StartOperateBackpack.GetUpdateInfoInSendBackpackGamepad(item, OperateAgent.OperateData, exchangeItemSetGamepad);
			if (updateInfoInSendBackpackGamepad == null)
			{
				Logic.Reset();
				return;
			}
			list.Add(updateInfoInSendBackpackGamepad);
		}
		HonamiStoryController.Instance.SendHonamiStoryBagOperateRequest(list);
	}

	public void Reset()
	{
		CacheBackpackWidth = -1;
		CacheDragItemPosition = -1;
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			panelBase.OnHoverEnd();
		}
	}
}
