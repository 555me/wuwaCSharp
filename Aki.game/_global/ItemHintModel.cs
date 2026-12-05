using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

[Model(0)]
public class ItemHintModel : ModelBase
{
	private const int HIGH_QUALITY = 4;

	private readonly MainInterfaceData MainInterfaceData = new MainInterfaceData();

	private readonly MainInterfaceData PriorInterfaceData = new MainInterfaceData();

	private List<ItemRewardData> ItemRewardDataArray = new List<ItemRewardData>();

	private readonly List<ItemRewardData> AchievementItemRewardDataArray = new List<ItemRewardData>();

	private bool VisibilityInternal;

	private static ItemHintModel? _Instance;

	public bool Visibility
	{
		get
		{
			return VisibilityInternal;
		}
		set
		{
			VisibilityInternal = value;
		}
	}

	public bool IsItemRewardListEmpty => ItemRewardDataArray.Count <= 0;

	public bool IsAchievementItemRewardListEmpty => AchievementItemRewardDataArray.Count <= 0;

	public bool IsMainInterfaceDataEmpty => MainInterfaceData.WaitList.Count <= 0;

	public bool IsPriorInterfaceDataEmpty => PriorInterfaceData.WaitList.Count <= 0;

	public static ItemHintModel Instance => _Instance;

	protected override bool OnInit()
	{
		VisibilityInternal = true;
		return true;
	}

	protected override bool OnClear()
	{
		MainInterfaceData.Clear();
		PriorInterfaceData.Clear();
		ItemRewardDataArray = new List<ItemRewardData>();
		return true;
	}

	public void AddItemRewardList(ItemRewardNotify itemRewardInfo)
	{
		ItemRewardData itemRewardData = new ItemRewardData();
		itemRewardData.ItemReward = itemRewardInfo;
		ItemRewardDataArray.Add(itemRewardData);
	}

	public void AddAchievementItemRewardList(ItemRewardNotify itemRewardInfo)
	{
		ItemRewardData itemRewardData = new ItemRewardData();
		itemRewardData.ItemReward = itemRewardInfo;
		AchievementItemRewardDataArray.Add(itemRewardData);
	}

	public void AddItemRewardTest()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		ItemRewardNotify val = ItemRewardNotify.Create();
		RewardItemInfo val2 = RewardItemInfo.Create();
		val2.Count = 1;
		val2.ItemId = 21010014;
		val2.ShowPlanId = 3;
		RewardItemInfoList val3 = new RewardItemInfoList();
		val3.ItemList.Add(val2);
		val.RewardItems.Add(0, val3);
		ItemRewardData itemRewardData = new ItemRewardData();
		itemRewardData.ItemReward = val;
		ItemRewardDataArray.Add(itemRewardData);
	}

	public ItemRewardData? ShiftItemRewardListFirst()
	{
		if (ItemRewardDataArray.Count > 0)
		{
			ItemRewardData result = ItemRewardDataArray[0];
			ItemRewardDataArray.RemoveAt(0);
			return result;
		}
		return null;
	}

	public ItemRewardData? ShiftAchievementItemRewardListFirst()
	{
		if (AchievementItemRewardDataArray.Count > 0)
		{
			ItemRewardData result = AchievementItemRewardDataArray[0];
			AchievementItemRewardDataArray.RemoveAt(0);
			return result;
		}
		return null;
	}

	public ItemRewardData PeekItemRewardListFirst()
	{
		return ItemRewardDataArray[0];
	}

	public void CleanItemRewardList()
	{
		ItemRewardDataArray = new List<ItemRewardData>();
	}

	public void MainInterfaceInsertItemRewardInfo(AddCountItemInfo[] addCountItemInfo)
	{
		foreach (AddCountItemInfo val in addCountItemInfo)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(val.Id);
			if (itemConfigData != null && itemConfigData.ShowInBag)
			{
				ItemRewardInfo itemRewardInfo = new ItemRewardInfo();
				itemRewardInfo.ItemCount = val.Count;
				itemRewardInfo.ItemId = val.Id;
				itemRewardInfo.Quality = itemConfigData.QualityId;
				if (itemConfigData.ItemType == InventoryDefine.EItemType.Phantom)
				{
					PriorInterfaceData.AddItemRewardInfo(itemRewardInfo);
				}
				else if (itemRewardInfo.Quality >= 4)
				{
					PriorInterfaceData.AddItemRewardInfo(itemRewardInfo);
				}
				else
				{
					MainInterfaceData.AddItemRewardInfo(itemRewardInfo);
				}
			}
		}
		MainInterfaceData.SortWaitList();
		PriorInterfaceData.SortWaitList();
	}

	public void AddItemToPriorInterfaceData(int itemId, int count, int qualityId)
	{
		ItemRewardInfo itemRewardInfo = new ItemRewardInfo();
		itemRewardInfo.ItemId = itemId;
		itemRewardInfo.ItemCount = count;
		itemRewardInfo.Quality = qualityId;
		PriorInterfaceData.AddItemRewardInfo(itemRewardInfo);
	}

	public ItemRewardInfo? ShiftMainInterfaceData()
	{
		if (MainInterfaceData.WaitList.Count > 0)
		{
			ItemRewardInfo result = MainInterfaceData.WaitList[0];
			MainInterfaceData.WaitList.RemoveAt(0);
			return result;
		}
		return null;
	}

	public ItemRewardInfo? ShiftPriorInterfaceData()
	{
		if (PriorInterfaceData.WaitList.Count > 0)
		{
			ItemRewardInfo result = PriorInterfaceData.WaitList[0];
			PriorInterfaceData.WaitList.RemoveAt(0);
			return result;
		}
		return null;
	}

	public void GmClear()
	{
		MainInterfaceData.WaitList.Clear();
		PriorInterfaceData.WaitList.Clear();
		CleanItemRewardList();
		AchievementItemRewardDataArray.Clear();
	}

	public static ItemHintModel GetOrCreateInstance()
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
		_Instance = new ItemHintModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemHintModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
