using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.PayShop;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

[Model(0)]
public class DockyardModel : ModelBase
{
	private Dictionary<int, DockyardItemBlockOriginalData> TrawlDataMap = new Dictionary<int, DockyardItemBlockOriginalData>();

	private Dictionary<int, DockyardItemBlockOriginalData> WareHouseDataMap = new Dictionary<int, DockyardItemBlockOriginalData>();

	private DockyardBackpackOriginalData BackpackData = new DockyardBackpackOriginalData();

	public bool IsPrintLog;

	public bool IsNeedShowExitConfirmBox = true;

	public int FishingCabinShape;

	private static DockyardModel? _Instance;

	public bool IsTrawlOpen => FishingModel.Instance.GetFishingTechUnlockByEffectType(EFishingTechType.TrawlTech);

	public int TrawlSize
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			float num = FishingModel.Instance.GetFishingCurrentLevelTechEffectByEffectType(EFishingTechType.TrawlTech);
			if (num > 0f)
			{
				FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById((int)num);
				return fishingTechEffectById.Params(0);
			}
			return 0;
		}
	}

	public bool IsQuicklySellOpen => BackpackData.QuicklySellDataId != 0;

	public int BackpackUseSize => BackpackData.BackpackUseSize;

	public int BackpackSize => BackpackData.BackpackSize;

	public List<List<int>> BackpackPosDataDoublyList => BackpackData.PosDataDoublyList;

	public int ShopId
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			int dockId = FishingModel.Instance.DockId;
			FishingPort fishingPortConfig = FishingConfig.Instance.GetFishingPortConfig(dockId);
			return fishingPortConfig.ShopId;
		}
	}

	public static DockyardModel Instance => _Instance;

	public void SetTrawlDataListFromServer(IEnumerable<FishingItemInfo> dataList)
	{
		TrawlDataMap.Clear();
		foreach (FishingItemInfo data in dataList)
		{
			DockyardItemBlockOriginalData value = new DockyardItemBlockOriginalData(data);
			TrawlDataMap[data.IncrId] = value;
		}
	}

	public DockyardItemBlockOriginalData? GetDataByTrawl(int uniqueId)
	{
		TrawlDataMap.TryGetValue(uniqueId, out DockyardItemBlockOriginalData value);
		return value;
	}

	public List<DockyardItemBlockOriginalData> GetTrawlDataList()
	{
		return new List<DockyardItemBlockOriginalData>(TrawlDataMap.Values);
	}

	public void SetTrawlData(FishingItemInfo data)
	{
		DockyardItemBlockOriginalData value = new DockyardItemBlockOriginalData(data);
		TrawlDataMap[data.IncrId] = value;
	}

	private void SetWareHouseDataListFromServer(IEnumerable<FishingItemInfo> dataList)
	{
		WareHouseDataMap.Clear();
		foreach (FishingItemInfo data in dataList)
		{
			DockyardItemBlockOriginalData value = new DockyardItemBlockOriginalData(data);
			WareHouseDataMap[data.IncrId] = value;
		}
	}

	public DockyardItemBlockOriginalData? GetDataByWareHouse(int uniqueId)
	{
		WareHouseDataMap.TryGetValue(uniqueId, out DockyardItemBlockOriginalData value);
		return value;
	}

	public List<DockyardItemBlockOriginalData> GetWareHouseDataList()
	{
		return new List<DockyardItemBlockOriginalData>(WareHouseDataMap.Values);
	}

	public int GetWareHouseDataSize()
	{
		return WareHouseDataMap.Count;
	}

	public void SetWareHouseData(FishingItemInfo data)
	{
		DockyardItemBlockOriginalData value = new DockyardItemBlockOriginalData(data);
		WareHouseDataMap[data.IncrId] = value;
	}

	public int GetQuicklySellId()
	{
		return BackpackData.QuicklySellDataId;
	}

	public float GetQuicklySellRatio()
	{
		return BackpackData.QuicklySellRatio;
	}

	public List<DockyardItemBlockOriginalData> GetBackpackItemList()
	{
		return BackpackData.GetBackpackItemList();
	}

	public void AddListItemReadFlag(int itemId)
	{
		NewFlagModel.Instance?.AddNewFlag(ELocalStoragePlayerKey.DockyardListItemRead, itemId);
		NewFlagModel.Instance?.SaveNewFlagConfig(ELocalStoragePlayerKey.DockyardListItemRead);
	}

	public bool CheckListItemReadFlag(int itemId)
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.DockyardListItemRead, itemId);
	}

	private void RefreshFishingCabinShape(int level)
	{
		FishingCabinShape = level;
	}

	public void SetFishingShipData(FishingShipInfo fishingShipData)
	{
		SetDockyardData(fishingShipData.CabinInfo);
	}

	public void SetDockyardData(CabinInfo dockyardData)
	{
		RefreshFishingCabinShape(dockyardData.CabinShape);
		BackpackData.SetBackpackDataListFromServer((IEnumerable<FishingItemInfo>)dockyardData.FishingItems);
		BackpackData.SetQuicklySellData(dockyardData.QuickSellShape, dockyardData.QuickSellRatio);
		SetTrawlDataListFromServer((IEnumerable<FishingItemInfo>)dockyardData.NetCabinItems);
		SetWareHouseDataListFromServer((IEnumerable<FishingItemInfo>)dockyardData.TempCabinItems);
		BackpackData.RefreshPosData();
	}

	public void UpdateDockyardData(CabinInfo dockyardData)
	{
		SetDockyardData(dockyardData);
		Log.Instance.Info((ELogModule)256, (ELogAuthor)10, "船舱数据刷新", default(ReadOnlySpan<(string, object)>));
	}

	public DockyardItemBlockOriginalData? GetItemBlockData(int uniqueId)
	{
		DockyardItemBlockOriginalData backpackItemData = BackpackData.GetBackpackItemData(uniqueId);
		if (backpackItemData != null)
		{
			return backpackItemData;
		}
		return WareHouseDataMap.GetValueOrDefault(uniqueId);
	}

	public List<PayShopGoods> GetShopDataList()
	{
		return PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)ShopId);
	}

	public int GetItemCountByItemId(int itemId)
	{
		return BackpackData.GetItemCountByItemId(itemId);
	}

	public List<DockyardItemBlockOriginalData> GetItemListByItemId(int itemId)
	{
		return BackpackData.GetItemListByItemId(itemId);
	}

	public static DockyardModel GetOrCreateInstance()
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
		_Instance = new DockyardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DockyardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
