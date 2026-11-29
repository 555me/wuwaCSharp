using System.Collections.Generic;

public class PhantomManageViewModel : PhantomManageViewModelBase<EPhantomManageViewData>
{
	public PhantomManageViewModel()
	{
		HashSet<int> value = new HashSet<int>();
		DataMap.Add(EPhantomManageViewData.SelectSet, value);
		List<ItemViewData> value2 = new List<ItemViewData>();
		DataMap.Add(EPhantomManageViewData.ItemDataList, value2);
	}

	public void SetSelectState(int uniqueId, bool add, bool notNotify = false)
	{
		HashSet<int> selectSet = GetSelectSet();
		if (add && !selectSet.Contains(uniqueId))
		{
			selectSet.Add(uniqueId);
		}
		else if (!add && selectSet.Contains(uniqueId))
		{
			selectSet.Remove(uniqueId);
		}
		SetSelectSet(selectSet, notNotify);
	}

	public void SwitchSelectState(int uniqueId, bool notNotify = false)
	{
		HashSet<int> selectSet = GetSelectSet();
		if (selectSet.Contains(uniqueId))
		{
			selectSet.Remove(uniqueId);
		}
		else
		{
			selectSet.Add(uniqueId);
		}
		SetSelectSet(selectSet, notNotify);
	}

	public HashSet<int> GetSelectSet()
	{
		object data = GetData(EPhantomManageViewData.SelectSet);
		if (data == null)
		{
			return new HashSet<int>();
		}
		return data as HashSet<int>;
	}

	private void SetSelectSet(HashSet<int>? selectSet, bool notNotify = false)
	{
		SetData(EPhantomManageViewData.SelectSet, selectSet, notNotify);
		InventoryModel.Instance.SetPhantomManageSelectSet(selectSet);
	}

	public void ClearSelectSet()
	{
		SetSelectSet(null);
	}

	public void SetItemDataList(ItemViewData[] itemDataList, bool notNotify = false)
	{
		SetData(EPhantomManageViewData.ItemDataList, itemDataList, notNotify);
	}

	public ItemViewData[] GetItemDataList()
	{
		return GetData(EPhantomManageViewData.ItemDataList) as ItemViewData[];
	}
}
