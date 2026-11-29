using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;

namespace CSharpScript.Game.Module.Item;

[Model(0)]
public class ItemModel : ModelBase
{
	public double LastCloseTimeStamp;

	private List<int> WaitItemList = new List<int>();

	private List<int> WaitPhantomList = new List<int>();

	private List<int> WaitVillageInfrTreeList = new List<int>();

	private List<int> GetItemConfigIdList = new List<int>();

	private static ItemModel? _Instance;

	public static ItemModel Instance => _Instance;

	protected override bool OnInit()
	{
		LastCloseTimeStamp = 0.0;
		WaitPhantomList = new List<int>();
		WaitVillageInfrTreeList = new List<int>();
		return true;
	}

	protected override bool OnClear()
	{
		WaitItemList.Clear();
		GetItemConfigIdList.Clear();
		WaitPhantomList.Clear();
		WaitVillageInfrTreeList.Clear();
		return true;
	}

	public void LoadGetItemConfigIdList()
	{
		GetItemConfigIdList = LocalStorage.GetPlayer<List<int>>(ELocalStoragePlayerKey.GetItemConfigListSaveKey) ?? new List<int>();
	}

	public void AddGetItemConfigIdList(int configId)
	{
		GetItemConfigIdList.Add(configId);
		SaveGetItemConfigIdList();
	}

	public bool IsGotItem(int configId)
	{
		return GetItemConfigIdList.Contains(configId);
	}

	public void SaveGetItemConfigIdList()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.GetItemConfigListSaveKey, GetItemConfigIdList);
	}

	public bool IsWaitItemListEmpty()
	{
		return WaitItemList.Count == 0;
	}

	public void PushWaitItemList(int itemId)
	{
		WaitItemList.Add(itemId);
	}

	public int? ShiftWaitItemList()
	{
		if (WaitItemList.Count == 0)
		{
			return null;
		}
		int value = WaitItemList[0];
		WaitItemList.RemoveAt(0);
		return value;
	}

	public bool IsWaitPhantomListEmpty()
	{
		return WaitPhantomList.Count == 0;
	}

	public void PushWaitPhantomItem(int uniqueId)
	{
		WaitPhantomList.Add(uniqueId);
	}

	public int? ShiftWaitPhantomList()
	{
		if (WaitPhantomList.Count == 0)
		{
			return null;
		}
		int value = WaitPhantomList[0];
		WaitPhantomList.RemoveAt(0);
		return value;
	}

	public bool IsWaitVillageInfrTreeListEmpty()
	{
		return WaitVillageInfrTreeList.Count == 0;
	}

	public void PushWaitVillageInfrTree(int treeId)
	{
		WaitVillageInfrTreeList.Add(treeId);
	}

	public int? ShiftWaitVillageInfrTree()
	{
		if (WaitVillageInfrTreeList.Count == 0)
		{
			return null;
		}
		int value = WaitVillageInfrTreeList[0];
		WaitVillageInfrTreeList.RemoveAt(0);
		return value;
	}

	public void GmClearWaitItemList()
	{
		WaitItemList = new List<int>();
	}

	public static ItemModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ItemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
