using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolShopData : SolarSchoolRecordBase
{
	private sealed class ShopRuntimeData
	{
		public int RandomSeed { get; }

		public int RefreshCycleIndex { get; }

		public IReadOnlyList<SolarSchoolShopGoodsData> GoodsList { get; }

		public IReadOnlyDictionary<int, int> BoughtCountMap { get; }

		public ShopRuntimeData(int randomSeed, int refreshCycleIndex, IReadOnlyList<SolarSchoolShopGoodsData> goodsList, IReadOnlyDictionary<int, int>? boughtCountMap = null)
		{
			RandomSeed = randomSeed;
			RefreshCycleIndex = refreshCycleIndex;
			GoodsList = goodsList;
			BoughtCountMap = boughtCountMap ?? new Dictionary<int, int>();
		}
	}

	private bool HasEnteredCurrentRefreshCycle;

	private readonly List<SolarSchoolShopGoodsData> GoodsList = new List<SolarSchoolShopGoodsData>();

	private readonly Dictionary<int, ShopRuntimeData> ShopDataMap = new Dictionary<int, ShopRuntimeData>();

	public List<SolarSchoolShopGoodsData> GetVisibleGoodsList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolShopGoodsData> list = new List<SolarSchoolShopGoodsData>(GoodsList);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			SolarSchoolShopGoods goods = list[num].Goods;
			int showConditionId = goods.ShowConditionId;
			if (!IsShopAvailable(list[num].ShopId) || (showConditionId != 0 && !ActivityConditionCenter.Instance.CheckGroup(showConditionId)))
			{
				list.RemoveAt(num);
			}
		}
		list.Sort(CompareShopGoodsById);
		return list;
	}

	private static int CompareShopGoodsById(SolarSchoolShopGoodsData first, SolarSchoolShopGoodsData second)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolShopGoods goods = first.Goods;
		int id = goods.Id;
		goods = second.Goods;
		return id.CompareTo(goods.Id);
	}

	public SolarSchoolShopGoodsData? GetGoods(int shopId, int goodsId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShopAvailable(shopId))
		{
			return null;
		}
		foreach (SolarSchoolShopGoodsData goods2 in GoodsList)
		{
			if (goods2.ShopId == shopId)
			{
				SolarSchoolShopGoods goods = goods2.Goods;
				if (goods.Id == goodsId)
				{
					return goods2;
				}
			}
		}
		return null;
	}

	public int GetBoughtCount(int shopId, IReadOnlyCollection<int>? goodsIds = null)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		Nullable shop = SolarSchoolConfig.Instance.GetShop(shopId);
		if (shop.HasValue && ShopDataMap.TryGetValue(shopId, out ShopRuntimeData value))
		{
			int refreshCycleIndex = value.RefreshCycleIndex;
			int currentWeek = SolarSchoolGamePlayModel.Instance.TimeData.GetCurrentWeek();
			SolarSchoolShop value2 = shop.Value;
			if (refreshCycleIndex == GetShopRefreshCycleIndex(currentWeek, value2.RefreshIntervalDays))
			{
				HashSet<int> hashSet = ((goodsIds == null) ? null : new HashSet<int>(goodsIds));
				long num = 0L;
				if (value.GoodsList.Count == 0)
				{
					foreach (KeyValuePair<int, int> item in value.BoughtCountMap)
					{
						if (hashSet == null || hashSet.Contains(item.Key))
						{
							num += item.Value;
						}
					}
				}
				else
				{
					HashSet<int> hashSet2 = new HashSet<int>();
					foreach (SolarSchoolShopGoodsData goods2 in value.GoodsList)
					{
						SolarSchoolShopGoods goods = goods2.Goods;
						if (!hashSet2.Add(goods.Id))
						{
							continue;
						}
						if (hashSet != null)
						{
							goods = goods2.Goods;
							if (!hashSet.Contains(goods.Id))
							{
								continue;
							}
						}
						num += goods2.BoughtCount;
					}
				}
				return (int)Math.Min(num, 2147483647L);
			}
		}
		return 0;
	}

	public bool ShouldShowEntryTip()
	{
		if (GoodsList.Count > 0)
		{
			return !HasEnteredCurrentRefreshCycle;
		}
		return false;
	}

	public void MarkCurrentCycleEntered()
	{
		if (GoodsList.Count > 0)
		{
			HasEnteredCurrentRefreshCycle = true;
		}
	}

	public bool IsShopOpen()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolShop> shopListByActivityId = SolarSchoolConfig.Instance.GetShopListByActivityId(SolarSchoolGamePlayModel.Instance.ActivityId);
		if (shopListByActivityId == null || shopListByActivityId.Count == 0)
		{
			return false;
		}
		foreach (SolarSchoolShop item in shopListByActivityId)
		{
			if (IsShopAvailable(item))
			{
				return true;
			}
		}
		return false;
	}

	public void Restore()
	{
		HasEnteredCurrentRefreshCycle = false;
		GoodsList.Clear();
		ShopDataMap.Clear();
	}

	public void Reset()
	{
		Restore();
	}

	public bool Refresh(int activityId, int currentWeek)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolShop> shopListByActivityId = SolarSchoolConfig.Instance.GetShopListByActivityId(activityId);
		if (shopListByActivityId == null || shopListByActivityId.Count == 0)
		{
			return false;
		}
		bool flag = false;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SolarSchoolShop item in shopListByActivityId)
		{
			SolarSchoolShop current = item;
			hashSet.Add(current.Id);
		}
		List<int> list = new List<int>();
		foreach (int key in ShopDataMap.Keys)
		{
			if (!hashSet.Contains(key))
			{
				list.Add(key);
			}
		}
		foreach (int item2 in list)
		{
			ShopDataMap.Remove(item2);
			flag = true;
		}
		bool result = false;
		bool flag2 = false;
		foreach (SolarSchoolShop item3 in shopListByActivityId)
		{
			SolarSchoolShop current4 = item3;
			int shopRefreshCycleIndex = GetShopRefreshCycleIndex(currentWeek, current4.RefreshIntervalDays);
			if (ShopDataMap.TryGetValue(current4.Id, out ShopRuntimeData value) && value.RefreshCycleIndex == shopRefreshCycleIndex && value.GoodsList.Count > 0)
			{
				result = true;
				continue;
			}
			int shopRefreshWeek = GetShopRefreshWeek(currentWeek, current4.RefreshIntervalDays);
			Nullable shopRefresh = SolarSchoolConfig.Instance.GetShopRefresh(current4.Id, shopRefreshWeek);
			if (!shopRefresh.HasValue)
			{
				flag |= ShopDataMap.Remove(current4.Id);
				continue;
			}
			int randomSeed = CreateRandomSeed();
			IReadOnlyDictionary<int, int> boughtCountMap = null;
			if (value != null && value.RefreshCycleIndex == shopRefreshCycleIndex)
			{
				randomSeed = value.RandomSeed;
				boughtCountMap = value.BoughtCountMap;
			}
			List<SolarSchoolShopGoodsData> goodsList = GenerateShopGoods(current4, shopRefresh.Value, currentWeek, randomSeed, boughtCountMap);
			ShopDataMap[current4.Id] = new ShopRuntimeData(randomSeed, shopRefreshCycleIndex, goodsList);
			result = true;
			flag2 = true;
			flag = true;
		}
		if (flag)
		{
			RebuildGoodsList(shopListByActivityId);
		}
		if (flag2)
		{
			HasEnteredCurrentRefreshCycle = false;
		}
		return result;
	}

	private bool IsShopAvailable(int shopId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable shop = SolarSchoolConfig.Instance.GetShop(shopId);
		if (shop.HasValue)
		{
			return IsShopAvailable(shop.Value);
		}
		return false;
	}

	private bool IsShopAvailable(SolarSchoolShop shop)
	{
		if (!SolarSchoolGamePlayModel.Instance.MapData.IsLocationAvailable(shop.LocationId))
		{
			return false;
		}
		if (shop.OpenConditionId != 0)
		{
			return ActivityConditionCenter.Instance.CheckGroup(shop.OpenConditionId);
		}
		return true;
	}

	private List<SolarSchoolShopGoodsData> GenerateShopGoods(SolarSchoolShop shop, SolarSchoolShopRefresh refresh, int currentWeek, int randomSeed, IReadOnlyDictionary<int, int>? boughtCountMap)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		uint randomState = (uint)randomSeed;
		List<(int, int)> list = new List<(int, int)>();
		for (int i = 0; i < refresh.GroupWeightsLength; i++)
		{
			Nullable val = refresh.GroupWeights(i);
			if (val.HasValue)
			{
				DicIntInt value = val.Value;
				int key = value.Key;
				value = val.Value;
				list.Add((key, value.Value));
			}
		}
		int num = PickGroup(list, NextRandom(ref randomState));
		if (num == 0)
		{
			return new List<SolarSchoolShopGoodsData>();
		}
		List<SolarSchoolShopGoods> list2 = new List<SolarSchoolShopGoods>();
		IReadOnlyList<SolarSchoolShopGoods> shopGoodsListByGroupId = SolarSchoolConfig.Instance.GetShopGoodsListByGroupId(num);
		if (shopGoodsListByGroupId != null)
		{
			list2.AddRange(shopGoodsListByGroupId);
		}
		List<SolarSchoolShopGoods> list3 = PickGoods(list2, shop.GroupMaxCount, ref randomState);
		List<SolarSchoolShopGoodsData> list4 = new List<SolarSchoolShopGoodsData>();
		foreach (SolarSchoolShopGoods item2 in list3)
		{
			SolarSchoolShopGoods current = item2;
			Nullable item = SolarSchoolConfig.Instance.GetItem(current.ItemId);
			if (item.HasValue)
			{
				int boughtCount = 0;
				if (boughtCountMap != null)
				{
					boughtCount = boughtCountMap.GetValueOrDefault(current.Id, 0);
				}
				list4.Add(new SolarSchoolShopGoodsData(shop.Id, current, item.Value, boughtCount));
			}
		}
		List<int> list5 = new List<int>(list4.Count);
		foreach (SolarSchoolShopGoodsData item3 in list4)
		{
			SolarSchoolShopGoods goods = item3.Goods;
			list5.Add(goods.Id);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("shopId", shop.Id);
		buffer[1] = ("currentWeek", currentWeek);
		buffer[2] = ("refreshWeek", refresh.Week);
		buffer[3] = ("groupId", num);
		buffer[4] = ("goodsIds", string.Join(",", list5));
		buffer[5] = ("randomSeed", randomSeed);
		instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 商店刷新", (ReadOnlySpan<(string, object)>)buffer);
		return list4;
	}

	private void RebuildGoodsList(IReadOnlyList<SolarSchoolShop> shops)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		GoodsList.Clear();
		foreach (SolarSchoolShop shop in shops)
		{
			SolarSchoolShop current = shop;
			if (ShopDataMap.TryGetValue(current.Id, out ShopRuntimeData value))
			{
				GoodsList.AddRange(value.GoodsList);
			}
		}
	}

	private int CreateRandomSeed()
	{
		int randomInteger = RandomSystem.GetRandomInteger();
		if (randomInteger == 0)
		{
			return 1;
		}
		return randomInteger;
	}

	private int PickGroup(IReadOnlyList<(int GroupId, int Weight)> groups, uint roll)
	{
		long num = 0L;
		foreach (var group in groups)
		{
			if (group.Weight > 0)
			{
				num += group.Weight;
			}
		}
		if (num == 0L)
		{
			return 0;
		}
		long num2 = roll % num;
		foreach (var group2 in groups)
		{
			if (group2.Weight > 0)
			{
				if (num2 < group2.Weight)
				{
					return group2.GroupId;
				}
				num2 -= group2.Weight;
			}
		}
		return 0;
	}

	private List<SolarSchoolShopGoods> PickGoods(IReadOnlyList<SolarSchoolShopGoods> goodsList, int maxCount, ref uint randomState)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolShopGoods> list = new List<SolarSchoolShopGoods>(goodsList);
		if (maxCount <= 0 || list.Count <= maxCount)
		{
			return list;
		}
		for (int i = 0; i < maxCount; i++)
		{
			int num = i + (int)(NextRandom(ref randomState) % (uint)(list.Count - i));
			List<SolarSchoolShopGoods> list2 = list;
			int index = i;
			int index2 = num;
			SolarSchoolShopGoods value = list[num];
			SolarSchoolShopGoods value2 = list[i];
			list2[index] = value;
			list[index2] = value2;
		}
		list.RemoveRange(maxCount, list.Count - maxCount);
		return list;
	}

	private static uint NextRandom(ref uint randomState)
	{
		randomState ^= randomState << 13;
		randomState ^= randomState >> 17;
		randomState ^= randomState << 5;
		return randomState;
	}

	private int GetShopRefreshCycleIndex(int currentWeek, int refreshIntervalDays)
	{
		int num = GetMondayAlignedInterval(refreshIntervalDays) / 7;
		return (Math.Max(1, currentWeek) - 1) / num + 1;
	}

	private int GetShopRefreshWeek(int currentWeek, int refreshIntervalDays)
	{
		int num = GetMondayAlignedInterval(refreshIntervalDays) / 7;
		return (Math.Max(1, currentWeek) - 1) / num * num + 1;
	}

	public int GetShopRefreshRemainingDays(int dayIndex)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolShop> shopListByActivityId = SolarSchoolConfig.Instance.GetShopListByActivityId(SolarSchoolGamePlayModel.Instance.ActivityId);
		if (shopListByActivityId == null || shopListByActivityId.Count == 0)
		{
			return 0;
		}
		int num = Math.Max(1, dayIndex);
		int firstMondayDayIndex = SolarSchoolUtils.GetFirstMondayDayIndex();
		if (num < firstMondayDayIndex)
		{
			return firstMondayDayIndex - num;
		}
		int num2 = int.MaxValue;
		foreach (SolarSchoolShop item in shopListByActivityId)
		{
			SolarSchoolShop current = item;
			int mondayAlignedInterval = GetMondayAlignedInterval(current.RefreshIntervalDays);
			num2 = Math.Min(num2, mondayAlignedInterval - (num - firstMondayDayIndex) % mondayAlignedInterval);
		}
		return num2;
	}

	private static int GetMondayAlignedInterval(int intervalDays)
	{
		return (Math.Max(1, intervalDays) + 7 - 1) / 7 * 7;
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolShopDataPb val = new SolarSchoolShopDataPb();
		foreach (KeyValuePair<int, ShopRuntimeData> item in ShopDataMap)
		{
			ShopRuntimeData value = item.Value;
			SolarSchoolShopRuntimeDataPb val2 = new SolarSchoolShopRuntimeDataPb();
			val2.ShopId = item.Key;
			val2.RandomSeed = value.RandomSeed;
			val2.RefreshCycleIndex = value.RefreshCycleIndex;
			foreach (SolarSchoolShopGoodsData goods2 in value.GoodsList)
			{
				if (goods2.BoughtCount > 0)
				{
					SolarSchoolShopGoodsBuyDataPb val3 = new SolarSchoolShopGoodsBuyDataPb();
					SolarSchoolShopGoods goods = goods2.Goods;
					val3.GoodsId = goods.Id;
					val3.BoughtCount = goods2.BoughtCount;
					val2.GoodsBuyData.Add(val3);
				}
			}
			val.ShopData.Add(val2);
		}
		gameData.Shop = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		Reset();
		if (gameData.Shop == null)
		{
			return;
		}
		foreach (SolarSchoolShopRuntimeDataPb shopDatum in gameData.Shop.ShopData)
		{
			if (shopDatum.ShopId <= 0 || shopDatum.RandomSeed == 0 || shopDatum.RefreshCycleIndex <= 0)
			{
				continue;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (SolarSchoolShopGoodsBuyDataPb goodsBuyDatum in shopDatum.GoodsBuyData)
			{
				if (goodsBuyDatum.GoodsId > 0 && goodsBuyDatum.BoughtCount > 0)
				{
					dictionary[goodsBuyDatum.GoodsId] = goodsBuyDatum.BoughtCount;
				}
			}
			ShopDataMap[shopDatum.ShopId] = new ShopRuntimeData(shopDatum.RandomSeed, shopDatum.RefreshCycleIndex, Array.Empty<SolarSchoolShopGoodsData>(), dictionary);
		}
	}
}
