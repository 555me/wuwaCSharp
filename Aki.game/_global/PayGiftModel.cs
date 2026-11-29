using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;

[Model(0)]
public class PayGiftModel : ModelBase
{
	public string Version = "";

	private List<PayPackageData> PayGiftDataList = new List<PayPackageData>();

	private List<PayShopGoods> PayShopGoodsList = new List<PayShopGoods>();

	private readonly Dictionary<int, PayShopGoods> PayShopGoodsMap = new Dictionary<int, PayShopGoods>();

	private readonly Dictionary<int, PayPackageData> PayGiftMap = new Dictionary<int, PayPackageData>();

	private List<int> TabList = new List<int>();

	private static PayGiftModel? _Instance;

	public static PayGiftModel Instance => _Instance;

	public void InitDataByServer(IReadOnlyList<PayGiftInfo> infos, bool needRefreshEvent = false)
	{
		if (infos.Count == 0)
		{
			return;
		}
		PayShopGoodsList = new List<PayShopGoods>();
		PayGiftDataList = new List<PayPackageData>();
		TabList = new List<int>();
		PayShopGoodsMap.Clear();
		PayGiftMap.Clear();
		List<string> list = new List<string>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (PayGiftInfo info in infos)
		{
			PayPackageData payPackageData = new PayPackageData();
			payPackageData.Phrase(info);
			list.Add(info.ProductId);
			PayGiftDataList.Add(payPackageData);
			PayShopGoodsList.Add(payPackageData.GetPayShopGoods());
			PayShopGoodsMap.Add(payPackageData.Id, payPackageData.GetPayShopGoods());
			PayGiftMap.Add(payPackageData.Id, payPackageData);
			if (!TabList.Contains(payPackageData.TabId) && payPackageData.ShowInShop())
			{
				TabList.Add(payPackageData.TabId);
			}
			if (payPackageData.ShopId == PayShopDefine.EPayShopTabType.GiftBag)
			{
				num++;
			}
			else if (payPackageData.ShopId == PayShopDefine.EPayShopTabType.NewPlayerShop)
			{
				num2++;
			}
			else
			{
				num3++;
			}
		}
		if (!needRefreshEvent)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int tab in TabList)
		{
			hashSet.Add(tab);
		}
		EventSystem.Instance.Emit(EEventName.RefreshGoodsList, (IReadOnlySet<int>)hashSet);
	}

	public bool IfHaveFreeGift()
	{
		foreach (PayPackageData payGiftData in PayGiftDataList)
		{
			if (payGiftData.Amount == "0")
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetTabList()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PayShopGoods payShopGoods in GetPayShopGoodsList())
		{
			if (payShopGoods.GetGetPayGiftData().ShowInShop() && payShopGoods.GetGetPayGiftData().CanShowInShopTab() && payShopGoods.CheckGoodIfShow())
			{
				hashSet.Add(payShopGoods.GetTabId());
			}
		}
		return new List<int>(hashSet);
	}

	public List<int> GetSkinTabList()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PayPackageData data in GetDataList())
		{
			if (data.ShowInSkinTab() && data.CanShowInShopTab())
			{
				hashSet.Add(data.TabId);
			}
		}
		return new List<int>(hashSet);
	}

	public PayShopGoods? GetPayShopGoodsById(int id)
	{
		if (PayShopGoodsMap.TryGetValue(id, out PayShopGoods value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)158, (ELogAuthor)28, "找不到对应的商品，检查配置或者协议顺序", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public List<PayPackageData> GetPayGiftDataList()
	{
		return PayGiftDataList;
	}

	public PayPackageData? GetPayGiftDataById(int id)
	{
		if (PayGiftMap.TryGetValue(id, out PayPackageData value))
		{
			return value;
		}
		return null;
	}

	public List<PayPackageData> GetPayGiftDataByType(EPayGiftType type)
	{
		return PayGiftDataList.FindAll((PayPackageData item) => item.Type == type);
	}

	public List<PayShopGoods> GetPayShopGoodsList()
	{
		return PayShopGoodsList;
	}

	public List<PayPackageData> GetDataList()
	{
		return PayGiftDataList;
	}

	public int GetGroupBoughtCount(int buyLimitGroup)
	{
		int num = 0;
		foreach (PayPackageData payGiftData in PayGiftDataList)
		{
			PayShopGoodsData payShopGoodsData = payGiftData.GetPayShopGoods()?.GetGoodsData();
			if (payShopGoodsData != null && payShopGoodsData.BuyLimitGroup == buyLimitGroup)
			{
				num += payShopGoodsData.BoughtCount;
			}
		}
		return num;
	}

	public static PayGiftModel GetOrCreateInstance()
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
		_Instance = new PayGiftModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayGiftModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
