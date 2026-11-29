using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class InsideInterfaceData
{
	private int CurIndex;

	private InterfaceDataUnit? CurUnit;

	private List<InterfaceDataUnit> InterfaceDataUnitArray = new List<InterfaceDataUnit>();

	public void Clear()
	{
		CurIndex = 0;
		InterfaceDataUnitArray = new List<InterfaceDataUnit>();
	}

	public bool IsEmpty()
	{
		if (CurUnit == null)
		{
			return true;
		}
		return CurUnit.WaitList.Count <= 0;
	}

	public ItemRewardInfo? ShiftFirstData()
	{
		if (CurUnit == null)
		{
			return null;
		}
		if (CurUnit.WaitList.Count > 0)
		{
			ItemRewardInfo result = CurUnit.WaitList[0];
			CurUnit.WaitList.RemoveAt(0);
			return result;
		}
		return null;
	}

	public int GetMaxCount()
	{
		if (CurUnit == null)
		{
			Log.Instance.Error((ELogModule)55, (ELogAuthor)8, "里列表当前单元无效!", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		return CurUnit.GetMaxCount();
	}

	public int GetAddItemTime()
	{
		if (CurUnit == null)
		{
			Log.Instance.Error((ELogModule)55, (ELogAuthor)8, "里列表当前单元无效!", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		return CurUnit.GetAddItemTime();
	}

	public void PostBattleViewOpen()
	{
		UpdateIndex();
		UpdateAllUnitMode();
	}

	private void UpdateIndex()
	{
		CurIndex++;
	}

	private void UpdateAllUnitMode()
	{
		foreach (InterfaceDataUnit item in InterfaceDataUnitArray)
		{
			item.Mode = EPlayMode.Fast;
		}
	}

	public void ShiftFirstUnit()
	{
		if (CurUnit == null)
		{
			Log.Instance.Info((ELogModule)55, (ELogAuthor)10, "里列表关闭时没有数据可以拿", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CurUnit.WaitList.Count > 0)
		{
			Log.Instance.Warn((ELogModule)55, (ELogAuthor)8, "里列表关闭时, 还有数据在队列中未开始播放!", default(ReadOnlySpan<(string, object)>));
		}
		if (InterfaceDataUnitArray.Count > 0)
		{
			InterfaceDataUnitArray.RemoveAt(0);
		}
		CurUnit = null;
		UpdateCurUnit();
	}

	public void InsertItemRewardInfo(AddCountItemInfo[] addCountItemInfo)
	{
		InterfaceDataUnit interfaceDataUnit = FindOrAddUnit();
		foreach (AddCountItemInfo val in addCountItemInfo)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(val.Id);
			if (itemConfigData != null && itemConfigData.ShowInBag)
			{
				ItemRewardInfo itemRewardInfo = new ItemRewardInfo();
				itemRewardInfo.ItemCount = val.Count;
				itemRewardInfo.ItemId = val.Id;
				itemRewardInfo.Quality = itemConfigData.QualityId;
				interfaceDataUnit.WaitList.Add(itemRewardInfo);
			}
		}
		UpdateCurUnit();
	}

	private void UpdateCurUnit()
	{
		if (CurUnit == null && InterfaceDataUnitArray.Count > 0)
		{
			CurUnit = InterfaceDataUnitArray[0];
		}
	}

	private InterfaceDataUnit FindOrAddUnit()
	{
		foreach (InterfaceDataUnit item in InterfaceDataUnitArray)
		{
			if (item.Index == CurIndex)
			{
				return item;
			}
		}
		InterfaceDataUnit interfaceDataUnit = new InterfaceDataUnit(CurIndex);
		InterfaceDataUnitArray.Add(interfaceDataUnit);
		return interfaceDataUnit;
	}
}
