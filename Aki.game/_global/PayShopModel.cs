using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.PayShop;
using Google.Protobuf.Collections;

[Model(0)]
public class PayShopModel : ModelBase
{
	private readonly Dictionary<PayShopDefine.EPayShopTabType, PayShopInfoData> PayShopInfoMap = new Dictionary<PayShopDefine.EPayShopTabType, PayShopInfoData>();

	private readonly Dictionary<PayShopDefine.EPayShopTabType, HashSet<int>> PayShopMap = new Dictionary<PayShopDefine.EPayShopTabType, HashSet<int>>();

	private readonly Dictionary<int, PayShopGoods> PayShopGoodsMap = new Dictionary<int, PayShopGoods>();

	private List<PayShopTabData> PayShopTabArray = new List<PayShopTabData>();

	private readonly Dictionary<int, PayShopRecommendData> PayShopRecommendData = new Dictionary<int, PayShopRecommendData>();

	private string DataVersionInternal = "";

	private int CurrentPayShopId;

	private bool ShopChangeDirty;

	private List<PayShopDefine.EPayShopTabType> CurrentPayShopTabTypeList = new List<PayShopDefine.EPayShopTabType>();

	public bool BusinessCompliance;

	public int ConsoleExtraPerformancePayGiftId;

	private readonly Dictionary<int, IPreviewPayGiftEntry> PreviewPayGiftEntryMap = new Dictionary<int, IPreviewPayGiftEntry>();

	private readonly Dictionary<PayShopDefine.EPayShopTabType, Func<bool>> VisibilityPredicates;

	private static PayShopModel? _Instance;

	public string Version
	{
		get
		{
			return DataVersionInternal;
		}
		set
		{
			DataVersionInternal = value;
		}
	}

	public static PayShopModel Instance => _Instance;

	public PayShopModel()
	{
		VisibilityPredicates = new Dictionary<PayShopDefine.EPayShopTabType, Func<bool>> { [PayShopDefine.EPayShopTabType.NewPlayerShop] = () => GetPayShopTabIdList(PayShopDefine.EPayShopTabType.NewPlayerShop, sort: false).Count > 0 };
	}

	public bool IsPayShopVisible(PayShopDefine.EPayShopTabType payShopId)
	{
		if (!VisibilityPredicates.TryGetValue(payShopId, out Func<bool> value))
		{
			return true;
		}
		return value();
	}

	public int GetCurrentPayShopId()
	{
		return CurrentPayShopId;
	}

	public Nullable GetTabInfoByPayShopIdId(int payShopId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (PayShopDefine.EPayShopTabType payShopId2 in GetPayShopIdList())
		{
			if (payShopId2 == (PayShopDefine.EPayShopTabType)payShopId)
			{
				int payShopInfoDynamicTabId = GetPayShopInfoDynamicTabId(payShopId2);
				return DynamicTabConfig.Instance.GetTabViewConfById(payShopInfoDynamicTabId);
			}
		}
		return null;
	}

	public void SetPayShopInfoList(IEnumerable<PayShopInfo> infoList)
	{
		foreach (PayShopInfo info in infoList)
		{
			RefreshPayShopInfo(info);
		}
		EventSystem.Instance.Emit(EEventName.RefreshAllPayShop, (IEnumerable<PayShopDefine.EPayShopTabType>)PayShopMap.Keys);
	}

	public void SetPayShopRecommendData(IEnumerable<PayShopRecommendConfigInfo> info)
	{
		foreach (PayShopRecommendConfigInfo item in info)
		{
			int id = item.Id;
			if (PayShopRecommendData.TryGetValue(id, out PayShopRecommendData value))
			{
				value.Phrase(item);
				continue;
			}
			PayShopRecommendData payShopRecommendData = new PayShopRecommendData();
			payShopRecommendData.Phrase(item);
			PayShopRecommendData[id] = payShopRecommendData;
		}
	}

	public bool CheckRecommendHasBought(int type, int boughtParam)
	{
		switch (type)
		{
		case 1:
			return false;
		case 3:
			return false;
		case 4:
			if (boughtParam < 0)
			{
				return false;
			}
			return PayGiftModel.Instance.GetPayShopGoodsById(boughtParam)?.IsSoldOut() ?? false;
		case 2:
			if (boughtParam < 0)
			{
				return false;
			}
			return Instance.GetPayShopGoods(boughtParam)?.IsSoldOut() ?? false;
		case 5:
			if (boughtParam < 0)
			{
				return false;
			}
			return PayGiftModel.Instance.GetPayShopGoodsById(boughtParam)?.IsSoldOut() ?? false;
		default:
			return false;
		}
	}

	public void SetPayShopTabData(IReadOnlyList<PayShopTabConfigInfo> info)
	{
		if (info.Count == 0)
		{
			return;
		}
		PayShopTabArray.Clear();
		foreach (PayShopTabConfigInfo item in info)
		{
			PayShopTabData payShopTabData = new PayShopTabData();
			payShopTabData.Phrase(item);
			PayShopTabArray.Add(payShopTabData);
		}
	}

	public void SetPayShopInfo(PayShopInfo info)
	{
		RefreshPayShopInfo(info);
		CurrentPayShopId = info.Id;
	}

	public void SetPayShopGoodsList(IEnumerable<PayShopItem> goodsInfoList)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PayShopItem goodsInfo in goodsInfoList)
		{
			if (PayShopGoodsMap.TryGetValue(goodsInfo.Id, out PayShopGoods value))
			{
				RefreshPayShopGoods(goodsInfo);
			}
			else
			{
				PayShopDefine.EPayShopTabType shopId = (PayShopDefine.EPayShopTabType)goodsInfo.ShopId;
				if (!PayShopMap.TryGetValue(shopId, out HashSet<int> value2))
				{
					value2 = new HashSet<int>();
				}
				value2.Add(goodsInfo.Id);
				PayShopMap[shopId] = value2;
				value = CreatePayShopGoods(goodsInfo, shopId);
			}
			hashSet.Add(value.GetTabId());
		}
		EventSystem.Instance.Emit(EEventName.RefreshGoodsList, (IReadOnlySet<int>)hashSet);
	}

	public PayShopInfoData GetPayShopInfoById(PayShopDefine.EPayShopTabType payShopId)
	{
		if (PayShopInfoMap.TryGetValue(payShopId, out PayShopInfoData value))
		{
			return value;
		}
		return null;
	}

	private void RefreshPayShopInfo(PayShopInfo info)
	{
		PayShopDefine.EPayShopTabType id = (PayShopDefine.EPayShopTabType)info.Id;
		RepeatedField<PayShopItem> items = info.Items;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PayShopItem item in items)
		{
			hashSet.Add(item.Id);
			CreatePayShopGoods(item, id);
		}
		PayShopMap[id] = hashSet;
		if (!PayShopInfoMap.TryGetValue(id, out PayShopInfoData value))
		{
			value = new PayShopInfoData();
		}
		value.Phrase(info);
		PayShopInfoMap[id] = value;
		ShopChangeDirty = true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ShopId", id);
		buffer[1] = ("goodsLength", hashSet.Count);
		instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:Root 刷新商城数据", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RefreshPayShopGoodsList(IEnumerable<PayShopItem> goodsInfoList)
	{
		foreach (PayShopItem goodsInfo in goodsInfoList)
		{
			RefreshPayShopGoods(goodsInfo);
		}
	}

	protected void RefreshPayShopGoods(PayShopItem goodsInfo)
	{
		PayShopGoodsData payShopGoodsData = new PayShopGoodsData();
		payShopGoodsData.Phrase(goodsInfo);
		if (PayShopGoodsMap.TryGetValue(goodsInfo.Id, out PayShopGoods value))
		{
			value.SetGoodsData(payShopGoodsData);
		}
	}

	private PayShopGoods CreatePayShopGoods(PayShopItem goodsInfo, PayShopDefine.EPayShopTabType payShopId)
	{
		PayShopGoodsData payShopGoodsData = new PayShopGoodsData();
		payShopGoodsData.Phrase(goodsInfo);
		PayShopGoods payShopGoods = new PayShopGoods(payShopId);
		payShopGoods.SetGoodsData(payShopGoodsData);
		PayShopGoodsMap[payShopGoodsData.Id] = payShopGoods;
		return payShopGoods;
	}

	public void UnLockPayShopGoods(IEnumerable<int> idList)
	{
		Dictionary<int, HashSet<int>> dictionary = new Dictionary<int, HashSet<int>>();
		foreach (int id in idList)
		{
			if (PayShopGoodsMap.TryGetValue(id, out PayShopGoods value))
			{
				value.SetUnLock();
				if (!dictionary.TryGetValue((int)value.PayShopId, out var value2))
				{
					value2 = new HashSet<int>();
				}
				value2.Add(value.GetTabId());
				dictionary[(int)value.PayShopId] = value2;
			}
		}
		ShopChangeDirty = true;
		EventSystem.Instance.Emit(EEventName.UnLockGoods, (IReadOnlyDictionary<int, HashSet<int>>)dictionary);
	}

	public List<PayShopDefine.EPayShopTabType> GetPayShopIdList()
	{
		if (!ShopChangeDirty)
		{
			return CurrentPayShopTabTypeList;
		}
		ShopChangeDirty = false;
		CurrentPayShopTabTypeList.Clear();
		foreach (PayShopDefine.EPayShopTabType key in PayShopMap.Keys)
		{
			CurrentPayShopTabTypeList.Add(key);
		}
		CurrentPayShopTabTypeList.Sort((PayShopDefine.EPayShopTabType aPayShopId, PayShopDefine.EPayShopTabType bPayShopId) =>
		{
			int payShopInfoSort = GetPayShopInfoSort(aPayShopId);
			int payShopInfoSort2 = GetPayShopInfoSort(bPayShopId);
			return (payShopInfoSort != payShopInfoSort2) ? (payShopInfoSort - payShopInfoSort2) : (aPayShopId - bPayShopId);
		});
		return CurrentPayShopTabTypeList;
	}

	public List<int> GetPayShopTabIdList(PayShopDefine.EPayShopTabType payShopId, bool sort = true)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (payShopId == PayShopDefine.EPayShopTabType.Recommend)
		{
			foreach (PayShopRecommendData needShowRecommendDatum in GetNeedShowRecommendData())
			{
				if (!hashSet.Contains(needShowRecommendDatum.Id))
				{
					hashSet.Add(needShowRecommendDatum.Id);
				}
			}
		}
		else
		{
			foreach (PayShopGoods item in CollectTabSourceGoods(payShopId))
			{
				if (IfGoodsContributeTab(payShopId, item))
				{
					hashSet.Add(item.GetTabId());
				}
			}
		}
		if (payShopId == PayShopDefine.EPayShopTabType.SkinShop)
		{
			foreach (int skinTab in PayGiftModel.Instance.GetSkinTabList())
			{
				hashSet.Add(skinTab);
			}
		}
		if (payShopId == PayShopDefine.EPayShopTabType.NewPlayerShop && WeekCardModel.Instance.GetViewModel(EWeekCardKind.NewPlayer).IsKindOpen())
		{
			hashSet.Add(1);
		}
		List<int> list = new List<int>(hashSet);
		if (sort)
		{
			list.Sort((int aTabId, int bTabId) =>
			{
				PayShopTabData payShopTabDataByPayShopIdAndTabId = GetPayShopTabDataByPayShopIdAndTabId(payShopId, aTabId);
				PayShopTabData payShopTabDataByPayShopIdAndTabId2 = GetPayShopTabDataByPayShopIdAndTabId(payShopId, bTabId);
				int num = payShopTabDataByPayShopIdAndTabId?.Sort ?? 0;
				int num2 = payShopTabDataByPayShopIdAndTabId2?.Sort ?? 0;
				return (num != num2) ? (num - num2) : (aTabId - bTabId);
			});
		}
		return list;
	}

	private List<PayShopGoods> CollectTabSourceGoods(PayShopDefine.EPayShopTabType payShopId)
	{
		List<PayShopGoods> list = new List<PayShopGoods>();
		if (PayShopMap.TryGetValue(payShopId, out HashSet<int> value))
		{
			foreach (int item in value)
			{
				if (PayShopGoodsMap.TryGetValue(item, out PayShopGoods value2))
				{
					list.Add(value2);
				}
			}
		}
		if (IfPayGiftRoutedShop(payShopId))
		{
			foreach (PayShopGoods payShopGoods in PayGiftModel.Instance.GetPayShopGoodsList())
			{
				if (payShopGoods.PayShopId == payShopId)
				{
					PayPackageData getPayGiftData = payShopGoods.GetGetPayGiftData();
					if (getPayGiftData != null && getPayGiftData.ShowInShop() && getPayGiftData.CanShowInShopTab())
					{
						list.Add(payShopGoods);
					}
				}
			}
		}
		return list;
	}

	private bool IfGoodsContributeTab(PayShopDefine.EPayShopTabType payShopId, PayShopGoods goods)
	{
		int tabId = goods.GetTabId();
		bool flag = payShopId == PayShopDefine.EPayShopTabType.NewPlayerShop;
		if (!flag && payShopId == PayShopDefine.EPayShopTabType.GiftBag)
		{
			foreach (int giftBagShopSpecialTab in PayShopDefine.GiftBagShopSpecialTabList)
			{
				if (giftBagShopSpecialTab == tabId)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag && !goods.CheckGoodIfShow())
		{
			return false;
		}
		PayShopTabData payShopTabDataByPayShopIdAndTabId = GetPayShopTabDataByPayShopIdAndTabId(payShopId, tabId);
		if (payShopTabDataByPayShopIdAndTabId != null && payShopTabDataByPayShopIdAndTabId.BeginTime > 0 && payShopTabDataByPayShopIdAndTabId.EndTime > 0)
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			if (serverTime < (double)payShopTabDataByPayShopIdAndTabId.BeginTime || serverTime > (double)payShopTabDataByPayShopIdAndTabId.EndTime)
			{
				return false;
			}
		}
		return true;
	}

	public int GetPayShopFirstTabId(PayShopDefine.EPayShopTabType payShopId)
	{
		if (!PayShopMap.TryGetValue(payShopId, out HashSet<int> value))
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in value)
		{
			if (!PayShopGoodsMap.TryGetValue(item, out PayShopGoods value2))
			{
				continue;
			}
			int tabId = value2.GetTabId();
			if (num == 0 && num2 == 0)
			{
				num = tabId;
				num2 = GetPayShopTabDataByPayShopIdAndTabId(payShopId, num)?.Sort ?? 0;
				continue;
			}
			int num3 = GetPayShopTabDataByPayShopIdAndTabId(payShopId, num)?.Sort ?? 0;
			if (num2 > num3 || (num2 == num3 && num > tabId))
			{
				num = tabId;
				num2 = num3;
			}
		}
		return num;
	}

	private bool IfPayGiftRoutedShop(PayShopDefine.EPayShopTabType payShopId)
	{
		return PayShopDefine.payGiftRoutedShopSet.Contains(payShopId);
	}

	private bool IfSkinShopGoods(PayShopDefine.EPayShopTabType payShopId)
	{
		return payShopId == PayShopDefine.EPayShopTabType.SkinShop;
	}

	public List<PayShopGoods> GetPayShopGoodsByTabType(PayShopDefine.EPayShopTabType payShopId, int tabId = 1)
	{
		List<PayShopGoods> list = new List<PayShopGoods>();
		if (IfPayGiftRoutedShop(payShopId))
		{
			foreach (PayShopGoods payShopGoods in PayGiftModel.Instance.GetPayShopGoodsList())
			{
				if (payShopGoods.PayShopId == payShopId && payShopGoods.GetGetPayGiftData().ShowInShop() && payShopGoods.GetGetPayGiftData().CanShowInShopTab())
				{
					list.Add(payShopGoods);
				}
			}
		}
		else if (IfSkinShopGoods(payShopId))
		{
			foreach (PayShopGoods payShopGoods2 in PayGiftModel.Instance.GetPayShopGoodsList())
			{
				if (payShopGoods2.GetTabId() == tabId && payShopGoods2.GetGetPayGiftData().ShowInSkinTab() && payShopGoods2.GetGetPayGiftData().CanShowInShopTab())
				{
					list.Add(payShopGoods2);
				}
			}
		}
		if (PayShopMap.TryGetValue(payShopId, out HashSet<int> value))
		{
			foreach (int item in value)
			{
				if (PayShopGoodsMap.TryGetValue(item, out PayShopGoods value2))
				{
					list.Add(value2);
				}
			}
		}
		return list;
	}

	public PayShopGoods GetGoodsInTab(PayShopDefine.EPayShopTabType payShopId, int itemConfigId)
	{
		List<PayShopGoods> list = new List<PayShopGoods>();
		if (PayShopMap.TryGetValue(payShopId, out HashSet<int> value))
		{
			foreach (int item in value)
			{
				if (PayShopGoodsMap.TryGetValue(item, out PayShopGoods value2))
				{
					list.Add(value2);
				}
			}
		}
		foreach (PayShopGoods item2 in list)
		{
			if (item2.GetItemData().ItemId == itemConfigId && item2.CheckGoodIfShow())
			{
				return item2;
			}
		}
		return null;
	}

	public List<PayShopGoods> GetPayShopTabData(PayShopDefine.EPayShopTabType payShopId, int tabId = 1, bool isSort = true)
	{
		if (payShopId == PayShopDefine.EPayShopTabType.None || payShopId == PayShopDefine.EPayShopTabType.Default)
		{
			return new List<PayShopGoods>();
		}
		List<PayShopGoods> payShopGoodsByTabType = GetPayShopGoodsByTabType(payShopId, tabId);
		List<PayShopGoods> list = new List<PayShopGoods>();
		foreach (PayShopGoods item in payShopGoodsByTabType)
		{
			if (item.GetTabId() == tabId && item.CheckGoodIfShow())
			{
				list.Add(item);
			}
		}
		if (isSort)
		{
			return SortPayShopGoods(payShopId, list);
		}
		return list;
	}

	private List<PayShopGoods> SortPayShopGoods(PayShopDefine.EPayShopTabType payShopId, List<PayShopGoods> goods)
	{
		if (GetPayShopInfoSortRule(payShopId) == 1)
		{
			List<PayShopGoods> list = new List<PayShopGoods>();
			List<PayShopGoods> list2 = new List<PayShopGoods>();
			List<PayShopGoods> list3 = new List<PayShopGoods>();
			foreach (PayShopGoods good in goods)
			{
				if (good.IsSoldOut())
				{
					list3.Add(good);
				}
				else if (good.IfCanBuy())
				{
					list.Add(good);
				}
				else
				{
					list2.Add(good);
				}
			}
			list.Sort(SortByQualityThenSortValueThenId);
			list2.Sort(SortBySortValueThenId);
			list3.Sort(SortByQualityThenSortValueThenId);
			List<PayShopGoods> list4 = new List<PayShopGoods>();
			list4.AddRange(list);
			list4.AddRange(list2);
			list4.AddRange(list3);
			return list4;
		}
		Comparison<PayShopGoods> sortFunctionByPayShopId = GetSortFunctionByPayShopId(payShopId);
		goods.Sort(sortFunctionByPayShopId);
		return goods;
	}

	private Comparison<PayShopGoods> GetSortFunctionByPayShopId(PayShopDefine.EPayShopTabType payShopId)
	{
		if (GetPayShopInfoSortRule(payShopId) == 1)
		{
			return RougeLikeSort;
		}
		return GoodsSort;
	}

	private int SortBySortValueThenId(PayShopGoods aGoods, PayShopGoods bGoods)
	{
		if (aGoods.GetGoodsData().GetSortValue() != bGoods.GetGoodsData().GetSortValue())
		{
			return aGoods.GetGoodsData().GetSortValue() - bGoods.GetGoodsData().GetSortValue();
		}
		return aGoods.GetGoodsId() - bGoods.GetGoodsId();
	}

	private int SortByQualityThenSortValueThenId(PayShopGoods aGoods, PayShopGoods bGoods)
	{
		if (aGoods.GetItemData().Quality != bGoods.GetItemData().Quality)
		{
			return bGoods.GetItemData().Quality - aGoods.GetItemData().Quality;
		}
		if (aGoods.GetGoodsData().GetSortValue() != bGoods.GetGoodsData().GetSortValue())
		{
			return aGoods.GetGoodsData().GetSortValue() - bGoods.GetGoodsData().GetSortValue();
		}
		return aGoods.GetGoodsId() - bGoods.GetGoodsId();
	}

	private int RougeLikeSort(PayShopGoods aGoods, PayShopGoods bGoods)
	{
		if (aGoods.IsSoldOut() != bGoods.IsSoldOut())
		{
			if (!aGoods.IsSoldOut())
			{
				return -1;
			}
			return 1;
		}
		if (aGoods.IfCanBuy() != bGoods.IfCanBuy())
		{
			if (!aGoods.IfCanBuy())
			{
				return 1;
			}
			return -1;
		}
		CSharpScript.Game.Module.PayShop.IItemData itemData = aGoods.GetItemData();
		CSharpScript.Game.Module.PayShop.IItemData itemData2 = bGoods.GetItemData();
		if (itemData.Quality != itemData2.Quality)
		{
			return itemData2.Quality - itemData.Quality;
		}
		if (aGoods.GetGoodsData().GetSortValue() != bGoods.GetGoodsData().GetSortValue())
		{
			return aGoods.GetGoodsData().GetSortValue() - bGoods.GetGoodsData().GetSortValue();
		}
		return aGoods.GetGoodsId() - bGoods.GetGoodsId();
	}

	private int GoodsSort(PayShopGoods aGoods, PayShopGoods bGoods)
	{
		if (aGoods.IsSoldOut() != bGoods.IsSoldOut())
		{
			if (!aGoods.IsSoldOut())
			{
				return -1;
			}
			return 1;
		}
		if (aGoods.IsLocked() != bGoods.IsLocked())
		{
			if (!aGoods.IsLocked())
			{
				return -1;
			}
			return 1;
		}
		bool flag = aGoods.IfCanBuy() || aGoods.IsShowTimePreview();
		bool flag2 = bGoods.IfCanBuy() || bGoods.IsShowTimePreview();
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		if (aGoods.GetGoodsData().GetSortValue() != bGoods.GetGoodsData().GetSortValue())
		{
			return aGoods.GetGoodsData().GetSortValue() - bGoods.GetGoodsData().GetSortValue();
		}
		CSharpScript.Game.Module.PayShop.IItemData itemData = aGoods.GetItemData();
		CSharpScript.Game.Module.PayShop.IItemData itemData2 = bGoods.GetItemData();
		if (itemData.Quality != itemData2.Quality)
		{
			return itemData2.Quality - itemData.Quality;
		}
		return aGoods.GetGoodsId() - bGoods.GetGoodsId();
	}

	public PayShopGoods? GetPayShopGoods(int goodsId)
	{
		return PayShopGoodsMap.GetValueOrDefault(goodsId);
	}

	public ICountDown GetPayShopCountDownData(PayShopDefine.EPayShopTabType payShopId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		long payShopUpdateTime = GetPayShopUpdateTime(payShopId);
		if (payShopUpdateTime <= 0)
		{
			return null;
		}
		(int, int) timeTypeData = PayShopGoods.GetTimeTypeData(payShopUpdateTime);
		double num = (double)payShopUpdateTime - Math.Ceiling(TimeUtil.Instance.GetServerTime());
		if (timeTypeData.Item1 == 0)
		{
			return (ICountDown)new CountDown
			{
				CountDownText = TextConfig.Instance.GetTextById("NotEnoughOneHour"),
				RemainingTime = num
			};
		}
		return TimeUtil.Instance.GetCountDownData(num);
	}

	public long GetPayShopUpdateTime(PayShopDefine.EPayShopTabType payShopId)
	{
		return GetPayShopInfoById(payShopId)?.UpdateTime ?? 0;
	}

	public void UpdatePayShopGoodsCount(int goodsId, int count)
	{
		if (!PayShopGoodsMap.TryGetValue(goodsId, out PayShopGoods value))
		{
			return;
		}
		if (value.IsLimitGoods())
		{
			value.AddBoughtCount(count);
			if (value.IsSoldOut())
			{
				EventSystem.Instance.Emit(EEventName.GoodsSoldOut, goodsId);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshGoods, goodsId, value.PayShopId, value.GetTabId());
	}

	public void UpdateActivityPayShopGoodsCount(int goodsId, int count)
	{
		if (PayShopGoodsMap.TryGetValue(goodsId, out PayShopGoods value) && value.IsLimitGoods())
		{
			value.AddBoughtCount(count);
		}
	}

	public List<PayShopGoods> GetNeedCheckGoods(PayShopDefine.EPayShopTabType payShopId)
	{
		List<PayShopGoods> list = new List<PayShopGoods>();
		foreach (PayShopGoods item in GetPayShopGoodsByTabType(payShopId))
		{
			if (item.IsShowInShop() && (item.InUpdateTime() || item.InUnPermanentSellTime() || item.WillSell()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool CheckPayShopEntranceHasRedDot()
	{
		if (!FunctionModel.Instance.IsOpen(10010))
		{
			return false;
		}
		foreach (PayShopDefine.EPayShopTabType payShopId in GetPayShopIdList())
		{
			if (CheckPayShopHasRedDot(payShopId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckPayShopHasRedDot(PayShopDefine.EPayShopTabType payShopId)
	{
		switch (payShopId)
		{
		case PayShopDefine.EPayShopTabType.Recommend:
			if (!MonthCardModel.Instance.GetPayButtonRedDotState())
			{
				return WeekCardModel.Instance.GetViewModel(EWeekCardKind.Normal).GetRedDotState();
			}
			return true;
		case PayShopDefine.EPayShopTabType.Recharge:
			if (LocalStorage.GetPlayer(ELocalStoragePlayerKey.PayShopRechargeRedDot, defaultValue: false))
			{
				return false;
			}
			return PayItemModel.Instance.HasBonusData();
		default:
		{
			PayShopDefine.EShopTabViewType payShopInfoTabViewType = (PayShopDefine.EShopTabViewType)GetPayShopInfoTabViewType(payShopId);
			bool flag = false;
			foreach (PayShopDefine.EShopTabViewType item in PayShopDefine.payShopViewTabType)
			{
				if (item == payShopInfoTabViewType)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
			foreach (int payShopTabId in GetPayShopTabIdList(payShopId, sort: false))
			{
				if (CheckPayShopTabHasRedDot(payShopId, payShopTabId))
				{
					return true;
				}
			}
			return false;
		}
		}
	}

	public bool CheckPayShopTabHasRedDot(PayShopDefine.EPayShopTabType payShopId, int tabId = 1)
	{
		switch (payShopId)
		{
		case PayShopDefine.EPayShopTabType.Recommend:
			return CheckRecommendPayShopTabRedDot(payShopId, tabId);
		case PayShopDefine.EPayShopTabType.NewPlayerShop:
			if (tabId == 1)
			{
				return WeekCardModel.Instance.GetViewModel(EWeekCardKind.NewPlayer).GetRedDotState();
			}
			break;
		}
		if (payShopId == PayShopDefine.EPayShopTabType.SkinShop && tabId != 1)
		{
			foreach (PayShopGoods payShopGoods in PayGiftModel.Instance.GetPayShopGoodsList())
			{
				if (payShopGoods.GetTabId() == tabId)
				{
					PayPackageData getPayGiftData = payShopGoods.GetGetPayGiftData();
					if (getPayGiftData.ShowInSkinTab() && getPayGiftData.CanShowInShopTab() && payShopGoods.GetIfNeedRemind())
					{
						return true;
					}
				}
			}
		}
		foreach (PayShopGoods payShopTabDatum in GetPayShopTabData(payShopId, tabId, isSort: false))
		{
			if (payShopTabDatum.GetIfNeedRemind())
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckRecommendPayShopTabRedDot(PayShopDefine.EPayShopTabType payShopId, int tabId = 1)
	{
		if (!GetPayShopTabIdList(payShopId, sort: false).Contains(tabId))
		{
			return false;
		}
		PayShopRecommendData recommendDataById = GetRecommendDataById(tabId);
		if (recommendDataById != null && recommendDataById.RecommendType == 1)
		{
			return MonthCardModel.Instance.GetPayButtonRedDotState();
		}
		if (recommendDataById != null && recommendDataById.RecommendType == 3)
		{
			return WeekCardModel.Instance.GetViewModel(EWeekCardKind.Normal).GetRedDotState();
		}
		return false;
	}

	public bool ReadShopItemCheckFlag(PayShopDefine.EPayShopTabType payShopId, int tabId = 1)
	{
		List<PayShopGoods> list = ((!IfPayGiftRoutedShop(payShopId)) ? GetPayShopTabData(payShopId, tabId, isSort: false) : PayGiftModel.Instance.GetPayShopGoodsList().FindAll((PayShopGoods g) => g.PayShopId == payShopId));
		bool flag = false;
		foreach (PayShopGoods item in list)
		{
			if (!item.IsSoldOut() && !item.IsLocked() && item.IfCanBuy() && !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, item.GetGoodsId()))
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, item.GetGoodsId());
				flag = true;
			}
		}
		if (flag)
		{
			NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.PayShopTabItemChecked);
		}
		return flag;
	}

	public bool CheckShopItemCheckFlag(PayShopDefine.EPayShopTabType payShopId, int tabId = 1)
	{
		List<PayShopGoods> list = ((!IfPayGiftRoutedShop(payShopId)) ? GetPayShopTabData(payShopId, tabId, isSort: false) : PayGiftModel.Instance.GetPayShopGoodsList().FindAll((PayShopGoods g) => g.PayShopId == payShopId));
		foreach (PayShopGoods item in list)
		{
			if (!item.IsSoldOut() && !item.IsLocked() && item.IfCanBuy() && !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, item.GetGoodsId()))
			{
				return true;
			}
		}
		return false;
	}

	public string GetPayShopItemQualitySpriteByItemIdAndQuality(int itemId, int quality)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId))
		{
		case InventoryDefine.EItemDataType.DangoAbyssItem:
		{
			AbyssQuality value3 = DangoAbyssConfig.Instance.GetAbyssQualityById(quality).Value;
			return value3.PayShopQualitySprite;
		}
		default:
			if (!HonamiStoryUtil.CheckIsPluginBoxItem(itemId))
			{
				QualityInfo value = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetQualityConfig(quality).Value;
				return value.PayShopQualitySprite;
			}
			goto case InventoryDefine.EItemDataType.HonamiStoryItem;
		case InventoryDefine.EItemDataType.HonamiStoryItem:
		{
			HonamiStoryItemQuality value2 = HonamiStoryConfig.Instance.GetHonamiStoryQuality(quality).Value;
			return value2.PayShopQualitySprite;
		}
		}
	}

	public int GetPayShopInfoTabViewType(PayShopDefine.EPayShopTabType payShopId)
	{
		return GetPayShopInfoById(payShopId)?.ShopTabViewType ?? 0;
	}

	public int GetPayShopInfoDynamicTabId(PayShopDefine.EPayShopTabType payShopId)
	{
		return GetPayShopInfoById(payShopId)?.DynamicTabId ?? 0;
	}

	public int GetPayShopInfoSortRule(PayShopDefine.EPayShopTabType payShopId)
	{
		return GetPayShopInfoById(payShopId)?.SortRule ?? 0;
	}

	public int GetPayShopInfoSort(PayShopDefine.EPayShopTabType payShopId)
	{
		return GetPayShopInfoById(payShopId)?.Sort ?? 0;
	}

	public void AddPreviewPayGiftEntry(int configId, IPreviewPayGiftEntry entry)
	{
		if (configId > 0)
		{
			PreviewPayGiftEntryMap[configId] = entry;
		}
	}

	public IPreviewPayGiftEntry? TryGetPreviewPayGiftEntry(int configId)
	{
		return PreviewPayGiftEntryMap.GetValueOrDefault(configId);
	}

	public void ClearPreviewPayGiftEntries()
	{
		if (PreviewPayGiftEntryMap.Count != 0)
		{
			PreviewPayGiftEntryMap.Clear();
		}
	}

	public PayGiftPreviewBuildResult? TryBuildConsoleExtraPayGiftPreview(int reasonId)
	{
		if (reasonId != 8001)
		{
			return null;
		}
		int consoleExtraPerformancePayGiftId = ConsoleExtraPerformancePayGiftId;
		if (consoleExtraPerformancePayGiftId <= 0)
		{
			return null;
		}
		ConsoleExtraPerformancePayGiftId = 0;
		PayPackageData payGiftDataById = PayGiftModel.Instance.GetPayGiftDataById(consoleExtraPerformancePayGiftId);
		if (payGiftDataById == null)
		{
			Log.Instance.Error((ELogModule)67, (ELogAuthor)28, "[ConsoleExtraPayGift] payGiftData missing, fallback to normal flow", new ReadOnlySpan<(string, object)>(("payGiftId", (object)consoleExtraPerformancePayGiftId)));
			return null;
		}
		List<RewardItemData> list = BuildPayGiftPreviewItemList(payGiftDataById);
		if (list.Count == 0)
		{
			Log.Instance.Warn((ELogModule)67, (ELogAuthor)28, "[ConsoleExtraPayGift] preview items empty, fallback", new ReadOnlySpan<(string, object)>(("payGiftId", (object)consoleExtraPerformancePayGiftId)));
			return null;
		}
		int configId = list[0].ConfigId;
		PreviewPayGiftEntry entry = new PreviewPayGiftEntry
		{
			EndStampSec = (long)Math.Floor(TimeUtil.Instance.GetServerTime()) + 2592000,
			Title = BuildPayGiftRewardTitleText(payGiftDataById),
			RewardListDesc = BuildPayGiftRewardDescText(payGiftDataById)
		};
		AddPreviewPayGiftEntry(configId, entry);
		return new PayGiftPreviewBuildResult
		{
			PreviewItems = list
		};
	}

	private List<RewardItemData> BuildPayGiftPreviewItemList(PayPackageData payGiftData)
	{
		if (payGiftData.ItemId <= 0 || payGiftData.ItemCount <= 0)
		{
			return new List<RewardItemData>();
		}
		int previewPayGiftItemTemplateId = PayShopConfig.Instance.GetPreviewPayGiftItemTemplateId();
		RewardItemData rewardItemData = new RewardItemData((previewPayGiftItemTemplateId > 0) ? previewPayGiftItemTemplateId : payGiftData.ItemId, payGiftData.ItemCount);
		rewardItemData.SetShowTimeFlag(value: true);
		int num = 1;
		List<RewardItemData> list = new List<RewardItemData>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<RewardItemData> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = rewardItemData;
		return list;
	}

	private string BuildPayGiftRewardTitleText(PayPackageData payGiftData)
	{
		int itemId = payGiftData.ItemId;
		if (itemId <= 0)
		{
			return "";
		}
		string text = InventoryConfig.Instance.GetItemConfigData(itemId)?.Name;
		if (text == null || StringUtils.IsEmpty(text))
		{
			return "";
		}
		return text;
	}

	private string BuildPayGiftRewardDescText(PayPackageData payGiftData)
	{
		int itemId = payGiftData.ItemId;
		if (itemId <= 0)
		{
			return "";
		}
		string name = InventoryConfig.Instance.GetItemConfigData(itemId).Name;
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Common_Get_PayGift", (string)null), new string[1] { ConfigMultiTextLang.GetLocalTextNew(name, (string)null) });
	}

	public List<int> GetPayShopInfoMoney(PayShopDefine.EPayShopTabType payShopId)
	{
		PayShopInfoData payShopInfoById = GetPayShopInfoById(payShopId);
		if (payShopInfoById == null)
		{
			return new List<int>();
		}
		return payShopInfoById.Money;
	}

	public List<int> GetPayShopTableList(int shopId)
	{
		List<PayShopTabData> list = new List<PayShopTabData>();
		foreach (PayShopTabData item in PayShopTabArray)
		{
			if (item.ShopId == shopId)
			{
				list.Add(item);
			}
		}
		List<int> list2 = new List<int>();
		list.Sort((PayShopTabData a, PayShopTabData b) => a.Sort - b.Sort);
		foreach (PayShopTabData item2 in list)
		{
			if (item2.Enable)
			{
				list2.Add(item2.TabId);
			}
		}
		return list2;
	}

	public PayShopTabData GetPayShopTabDataByPayShopIdAndTabId(PayShopDefine.EPayShopTabType payShopId, int tabId)
	{
		foreach (PayShopTabData item in PayShopTabArray)
		{
			if (item.ShopId == (int)payShopId && item.TabId == tabId)
			{
				return item;
			}
		}
		return null;
	}

	public List<PayShopRecommendData> GetRecommendData()
	{
		List<PayShopRecommendData> list = new List<PayShopRecommendData>();
		foreach (PayShopRecommendData value in PayShopRecommendData.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<PayShopRecommendData> GetNeedShowRecommendData()
	{
		List<PayShopRecommendData> list = new List<PayShopRecommendData>();
		foreach (PayShopRecommendData value in PayShopRecommendData.Values)
		{
			if (value.Show)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public PayShopRecommendData GetRecommendDataById(int id)
	{
		if (PayShopRecommendData.TryGetValue(id, out PayShopRecommendData value))
		{
			return value;
		}
		return null;
	}

	public void ClearData()
	{
		PayShopInfoMap.Clear();
		PayShopMap.Clear();
		PayShopGoodsMap.Clear();
		PreviewPayGiftEntryMap.Clear();
		ConsoleExtraPerformancePayGiftId = 0;
	}

	public static PayShopModel GetOrCreateInstance()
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
		_Instance = new PayShopModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PayShopModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
