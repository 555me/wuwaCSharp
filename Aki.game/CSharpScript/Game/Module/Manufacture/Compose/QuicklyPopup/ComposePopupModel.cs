using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Item.Data;
using CSharpScript.Game.Module.Manufacture.Common;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

[Model(0)]
public class ComposePopupModel : ModelBase
{
	private static ComposePopupModel? _Instance;

	public static ComposePopupModel Instance => _Instance;

	public List<IComposeItemData>? GetComposeMaterialList(int itemId)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId);
		if (!synthesisFormulaByItemId.HasValue)
		{
			return null;
		}
		List<IComposeItemData> list = new List<IComposeItemData>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			SynthesisFormula value = synthesisFormulaByItemId.Value;
			if (num2 >= value.ConsumeItemsLength)
			{
				break;
			}
			value = synthesisFormulaByItemId.Value;
			Nullable val = value.ConsumeItems(num);
			if (val.HasValue)
			{
				IComposeItemData composeItemData = new IComposeItemData();
				OneItemConfig value2 = val.Value;
				composeItemData.ItemId = value2.ItemId;
				value2 = val.Value;
				composeItemData.RequiredNum = value2.Count;
				list.Add(composeItemData);
			}
			num++;
		}
		return list;
	}

	public int GetMaxCreateCountNormal(int itemId, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		List<IComposeItemData> composeMaterialList = GetComposeMaterialList(itemId);
		int num = (useGift ? GetMaxGiftExchangeCount(itemId, usedItemMap) : 0);
		if (composeMaterialList == null)
		{
			return num;
		}
		int num2 = int.MaxValue;
		foreach (IComposeItemData item in composeMaterialList)
		{
			int num3 = InventoryModel.Instance.GetItemCountByConfigId(item.ItemId) - (usedItemMap?.GetValueOrDefault(item.ItemId, 0) ?? 0);
			if (useGift)
			{
				num3 += GetMaxGiftExchangeCount(item.ItemId, usedItemMap);
			}
			int val = num3 / item.RequiredNum;
			num2 = Math.Min(num2, val);
		}
		if (num2 == int.MaxValue)
		{
			return num;
		}
		return num2 + num;
	}

	public List<IComposeItemData>? CalcMaterialListNormal(int itemId, int count, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId);
		if (!synthesisFormulaByItemId.HasValue)
		{
			return null;
		}
		if (count <= 0)
		{
			return new List<IComposeItemData>();
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(usedItemMap ?? new Dictionary<int, int>());
		List<IComposeItemData> list = new List<IComposeItemData>();
		int maxCreateCountNormal = GetMaxCreateCountNormal(itemId, useGift: false, dictionary);
		if (maxCreateCountNormal >= count)
		{
			useGift = false;
		}
		var (num, list2) = TryExchangeByGift(itemId, useGift, count, maxCreateCountNormal, dictionary);
		AccumulateUsedMap(dictionary, list2);
		if (num <= 0)
		{
			return MergeDuplicateItems(list2);
		}
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			SynthesisFormula value = synthesisFormulaByItemId.Value;
			if (num3 >= value.ConsumeItemsLength)
			{
				break;
			}
			value = synthesisFormulaByItemId.Value;
			Nullable val = value.ConsumeItems(num2);
			if (val.HasValue)
			{
				OneItemConfig value2 = val.Value;
				int num4 = value2.Count * num;
				int num5 = Math.Min(InventoryModel.Instance.GetItemCountByConfigId(value2.ItemId) - dictionary.GetValueOrDefault(value2.ItemId, 0), num4);
				list.Add(new IComposeItemData
				{
					ItemId = value2.ItemId,
					RequiredNum = num5
				});
				dictionary[value2.ItemId] = dictionary.GetValueOrDefault(value2.ItemId, 0) + num5;
				num4 -= num5;
				if (useGift && num4 > 0)
				{
					List<IComposeItemData> list3 = CalcGiftExchangeList(value2.ItemId, num4, null, dictionary);
					if (list3 != null)
					{
						list2.AddRange(list3);
						AccumulateUsedMap(dictionary, list3);
						num4 = 0;
					}
				}
				if (num4 > 0)
				{
					return null;
				}
			}
			num2++;
		}
		List<IComposeItemData> list4 = list2;
		int num6 = list.Count + list4.Count;
		List<IComposeItemData> list5 = new List<IComposeItemData>(num6);
		CollectionsMarshal.SetCount(list5, num6);
		Span<IComposeItemData> span = CollectionsMarshal.AsSpan(list5);
		int num7 = 0;
		Span<IComposeItemData> span2 = CollectionsMarshal.AsSpan(list);
		span2.CopyTo(span.Slice(num7, span2.Length));
		num7 += span2.Length;
		Span<IComposeItemData> span3 = CollectionsMarshal.AsSpan(list4);
		span3.CopyTo(span.Slice(num7, span3.Length));
		num7 += span3.Length;
		return MergeDuplicateItems(list5);
	}

	public List<IComposeItemData>? GetComposeMaterialListPurification(int itemId)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId);
		if (!synthesisFormulaByItemId.HasValue)
		{
			return null;
		}
		List<IComposeItemData> list = new List<IComposeItemData>();
		Queue<IComposeItemData> val = new Queue<IComposeItemData>(4);
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		SynthesisFormula value;
		while (true)
		{
			int num2 = num;
			value = synthesisFormulaByItemId.Value;
			if (num2 < value.ConsumeItemsLength)
			{
				value = synthesisFormulaByItemId.Value;
				Nullable val2 = value.ConsumeItems(num);
				if (val2.HasValue)
				{
					OneItemConfig value2 = val2.Value;
					val.Push(new IComposeItemData
					{
						ItemId = value2.ItemId,
						RequiredNum = value2.Count
					});
					hashSet.Add(value2.ItemId);
				}
				num++;
				continue;
			}
			break;
		}
		while (val.Size > 0)
		{
			IComposeItemData composeItemData = val.Pop();
			list.Add(composeItemData);
			Nullable synthesisFormulaByItemId2 = ComposeConfig.Instance.GetSynthesisFormulaByItemId(composeItemData.ItemId);
			if (!synthesisFormulaByItemId2.HasValue)
			{
				continue;
			}
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				value = synthesisFormulaByItemId2.Value;
				if (num4 >= value.ConsumeItemsLength)
				{
					break;
				}
				value = synthesisFormulaByItemId2.Value;
				Nullable val3 = value.ConsumeItems(num3);
				if (val3.HasValue)
				{
					OneItemConfig value3 = val3.Value;
					int itemId2 = value3.ItemId;
					if (hashSet.Contains(itemId2))
					{
						Log.Instance.Error((ELogModule)176, (ELogAuthor)91, $"[ComposePopupModel] 检测到配方合成链条上存在重复的itemId: {itemId2}", default(ReadOnlySpan<(string, object)>));
						break;
					}
					hashSet.Add(itemId2);
					val.Push(new IComposeItemData
					{
						ItemId = itemId2,
						RequiredNum = value3.Count * composeItemData.RequiredNum
					});
				}
				num3++;
			}
		}
		return list;
	}

	public Dictionary<int, int>? GetLowestLevelExchangeMap(int itemId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId);
		if (!synthesisFormulaByItemId.HasValue)
		{
			return null;
		}
		Dictionary<int, (int, int)> dictionary = new Dictionary<int, (int, int)>();
		int? num = null;
		Queue<int> val = new Queue<int>(4);
		SynthesisFormula value = synthesisFormulaByItemId.Value;
		if (value.ConsumeItemsLength == 0)
		{
			return null;
		}
		value = synthesisFormulaByItemId.Value;
		Nullable val2 = value.ConsumeItems(0);
		if (val2.HasValue)
		{
			OneItemConfig value2 = val2.Value;
			val.Push(value2.ItemId);
			dictionary[value2.ItemId] = (itemId, value2.Count);
			num = value2.ItemId;
		}
		while (val.Size > 0)
		{
			int num2 = val.Pop();
			Nullable synthesisFormulaByItemId2 = ComposeConfig.Instance.GetSynthesisFormulaByItemId(num2);
			if (!synthesisFormulaByItemId2.HasValue)
			{
				continue;
			}
			value = synthesisFormulaByItemId2.Value;
			if (value.ConsumeItemsLength == 0)
			{
				continue;
			}
			value = synthesisFormulaByItemId2.Value;
			Nullable val3 = value.ConsumeItems(0);
			if (val3.HasValue)
			{
				OneItemConfig value3 = val3.Value;
				if (dictionary.ContainsKey(value3.ItemId))
				{
					Log.Instance.Error((ELogModule)176, (ELogAuthor)91, $"[ComposePopupModel] 检测到配方合成链条上存在重复的itemId: {value3.ItemId}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					val.Push(value3.ItemId);
					dictionary[value3.ItemId] = (num2, value3.Count);
					num = value3.ItemId;
				}
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		dictionary2[num.Value] = 1;
		while (dictionary.ContainsKey(num.Value))
		{
			(int, int) tuple = dictionary[num.Value];
			dictionary2[tuple.Item1] = dictionary2[num.Value] * tuple.Item2;
			num = tuple.Item1;
		}
		return dictionary2;
	}

	public int GetMaxCreateCountPurification(int itemId, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		List<IComposeItemData>? composeMaterialListPurification = GetComposeMaterialListPurification(itemId);
		int num = (useGift ? GetMaxGiftExchangeCount(itemId, usedItemMap) : 0);
		if (composeMaterialListPurification == null)
		{
			return num;
		}
		Dictionary<int, int> lowestLevelExchangeMap = GetLowestLevelExchangeMap(itemId);
		int num2 = 0;
		foreach (IComposeItemData item in GetComposeMaterialListPurification(itemId))
		{
			int itemId2 = item.ItemId;
			int num3 = InventoryModel.Instance.GetItemCountByConfigId(itemId2) - (usedItemMap?.GetValueOrDefault(itemId2, 0) ?? 0);
			num2 += num3 * lowestLevelExchangeMap[itemId2];
			if (useGift)
			{
				int maxGiftExchangeCount = GetMaxGiftExchangeCount(itemId2, usedItemMap);
				num2 += maxGiftExchangeCount * lowestLevelExchangeMap[itemId2];
			}
		}
		return num2 / lowestLevelExchangeMap[itemId] + num;
	}

	public List<IComposeItemData>? CalcMaterialListPurification(int itemId, int count, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		if (!ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId).HasValue)
		{
			if (!useGift)
			{
				return null;
			}
			return CalcGiftExchangeList(itemId, count, null, usedItemMap);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(usedItemMap ?? new Dictionary<int, int>());
		List<IComposeItemData> list = new List<IComposeItemData>();
		int maxCreateCountPurification = GetMaxCreateCountPurification(itemId, useGift: false, dictionary);
		if (maxCreateCountPurification >= count)
		{
			useGift = false;
		}
		var (num, list2) = TryExchangeByGift(itemId, useGift, count, maxCreateCountPurification, dictionary);
		AccumulateUsedMap(dictionary, list2);
		if (num <= 0)
		{
			return MergeDuplicateItems(list2);
		}
		Dictionary<int, int> lowestLevelExchangeMap = GetLowestLevelExchangeMap(itemId);
		int num2 = lowestLevelExchangeMap[itemId] * num;
		foreach (IComposeItemData item in GetComposeMaterialListPurification(itemId))
		{
			int itemId2 = item.ItemId;
			int num3 = lowestLevelExchangeMap[itemId2];
			int num4 = InventoryModel.Instance.GetItemCountByConfigId(itemId2) - dictionary.GetValueOrDefault(itemId2, 0);
			if (num4 > 0)
			{
				int num5 = Math.Min(num4, num2 / num3);
				list.Add(new IComposeItemData
				{
					ItemId = itemId2,
					RequiredNum = num5
				});
				dictionary[itemId2] = dictionary.GetValueOrDefault(itemId2, 0) + num5;
				num2 -= num5 * num3;
			}
			if (useGift && num2 > 0)
			{
				int maxGiftExchangeCount = GetMaxGiftExchangeCount(itemId2, dictionary);
				if (maxGiftExchangeCount > 0)
				{
					int num6 = Math.Min(maxGiftExchangeCount, num2 / num3);
					List<IComposeItemData> list3 = CalcGiftExchangeList(itemId2, num6, null, dictionary);
					list2.AddRange(list3);
					AccumulateUsedMap(dictionary, list3);
					num2 -= num6 * num3;
				}
			}
			if (num2 <= 0)
			{
				break;
			}
		}
		if (num2 > 0)
		{
			return null;
		}
		List<IComposeItemData> list4 = list2;
		int num7 = list.Count + list4.Count;
		List<IComposeItemData> list5 = new List<IComposeItemData>(num7);
		CollectionsMarshal.SetCount(list5, num7);
		Span<IComposeItemData> span = CollectionsMarshal.AsSpan(list5);
		int num8 = 0;
		Span<IComposeItemData> span2 = CollectionsMarshal.AsSpan(list);
		span2.CopyTo(span.Slice(num8, span2.Length));
		num8 += span2.Length;
		Span<IComposeItemData> span3 = CollectionsMarshal.AsSpan(list4);
		span3.CopyTo(span.Slice(num8, span3.Length));
		num8 += span3.Length;
		return MergeDuplicateItems(list5);
	}

	private (int, List<IComposeItemData>) TryExchangeByGift(int itemId, bool useGift, int count, int maxMakeCount, Dictionary<int, int>? usedItemMap = null)
	{
		if (useGift && maxMakeCount < count)
		{
			int num = Math.Min(GetMaxGiftExchangeCount(itemId, usedItemMap), count);
			List<IComposeItemData> list = CalcGiftExchangeList(itemId, num, null, usedItemMap);
			if (num > 0 && list != null)
			{
				return (count - num, list);
			}
		}
		return (count, new List<IComposeItemData>());
	}

	public List<ISelectedData>? GetExchangeItemDataList(int itemId, int count, Dictionary<int, int>? usedItemMap = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MaterialReplace> exchangeList = ComposeConfig.Instance.GetExchangeList();
		if (exchangeList == null)
		{
			return null;
		}
		Nullable val = null;
		foreach (MaterialReplace item in exchangeList)
		{
			MaterialReplace current = item;
			if (current.ItemId == itemId)
			{
				val = current;
				break;
			}
		}
		if (!val.HasValue)
		{
			return null;
		}
		ComposeModel instance = ComposeModel.Instance;
		MaterialReplace value = val.Value;
		List<ISingleItemInfo> list = instance.GetExchangeMaterialListByGroupId(value.GroupId).FindAll((ISingleItemInfo item) => item.Proto_ItemId != itemId && CanUseAsExchangeMaterial(item.Proto_ItemId, itemId));
		int exchangeCountByData = ComposeModel.Instance.GetExchangeCountByData(ComposeModel.Instance.GetExchangeDataById(itemId));
		if (list == null || list.Count == 0)
		{
			return null;
		}
		Dictionary<int, int> availableMap = new Dictionary<int, int>();
		foreach (ISingleItemInfo item2 in list)
		{
			int num = usedItemMap?.GetValueOrDefault(item2.Proto_ItemId, 0) ?? 0;
			availableMap[item2.Proto_ItemId] = Math.Max(0, item2.Proto_ItemNum - num);
		}
		list.Sort((ISingleItemInfo a, ISingleItemInfo b) =>
		{
			int num6 = availableMap[a.Proto_ItemId];
			int num7 = availableMap[b.Proto_ItemId];
			return (num6 != num7) ? (num7 - num6) : (a.Proto_ItemId - b.Proto_ItemId);
		});
		int num2 = 0;
		foreach (ISingleItemInfo item3 in list)
		{
			num2 += availableMap[item3.Proto_ItemId] / exchangeCountByData;
		}
		if (num2 < count)
		{
			return null;
		}
		List<ISelectedData> list2 = new List<ISelectedData>();
		int num3 = count;
		foreach (ISingleItemInfo item4 in list)
		{
			if (num3 <= 0)
			{
				break;
			}
			int num4 = availableMap[item4.Proto_ItemId] / exchangeCountByData;
			if (num4 > 0)
			{
				int num5 = Math.Min(num4, num3);
				list2.Add(new SelectedData
				{
					ItemId = item4.Proto_ItemId,
					IncId = 0,
					Count = num5 * exchangeCountByData,
					SelectedCount = item4.Proto_ItemNum
				});
				num3 -= num5;
			}
		}
		return list2;
	}

	private bool CanUseAsExchangeMaterial(int materialItemId, int targetItemId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MaterialReplace> exchangeList = ComposeConfig.Instance.GetExchangeList();
		if (exchangeList == null)
		{
			return true;
		}
		Nullable val = null;
		foreach (MaterialReplace item in exchangeList)
		{
			MaterialReplace current = item;
			if (current.ItemId == materialItemId)
			{
				val = current;
				break;
			}
		}
		if (!val.HasValue)
		{
			return true;
		}
		ComposeConfig instance = ComposeConfig.Instance;
		MaterialReplace value = val.Value;
		Nullable exchangeParamById = instance.GetExchangeParamById(value.ExchangeParam);
		if (!exchangeParamById.HasValue)
		{
			return true;
		}
		ExchangeParam value2 = exchangeParamById.Value;
		if (!value2.IsSingleDirection)
		{
			return true;
		}
		value2 = exchangeParamById.Value;
		Nullable target = value2.Target;
		if (!target.HasValue)
		{
			return false;
		}
		IntPair value3 = target.Value;
		return value3.Item1 == targetItemId;
	}

	public int GetMaxGiftExchangeCount(int itemId, Dictionary<int, int>? usedItemMap = null)
	{
		int num = 0;
		foreach (int item in ItemAccessedFromGiftPathConfig.Instance.GetGiftItemGroupById(itemId, ignoreNotExistError: true))
		{
			int num2 = InventoryModel.Instance.GetItemCountByConfigId(item) - (usedItemMap?.GetValueOrDefault(item, 0) ?? 0);
			if (num2 > 0)
			{
				int giftInnerCount = GetGiftInnerCount(item, itemId);
				num += giftInnerCount * num2;
			}
		}
		return num;
	}

	public List<IComposeItemData>? CalcGiftExchangeList(int itemId, int count, bool? sortLowToHigh = null, Dictionary<int, int>? usedItemMap = null)
	{
		int maxGiftExchangeCount = GetMaxGiftExchangeCount(itemId, usedItemMap);
		if (count > maxGiftExchangeCount)
		{
			return null;
		}
		List<IComposeItemData> list = new List<IComposeItemData>();
		List<int> giftItemGroupById = ItemAccessedFromGiftPathConfig.Instance.GetGiftItemGroupById(itemId, ignoreNotExistError: true);
		if (sortLowToHigh.HasValue)
		{
			giftItemGroupById.Sort((int a, int b) =>
			{
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				Nullable config = ItemConfig.Instance.GetConfig(a);
				Nullable config2 = ItemConfig.Instance.GetConfig(b);
				ItemInfo value;
				if (!sortLowToHigh.Value)
				{
					value = config2.Value;
					int qualityId = value.QualityId;
					value = config.Value;
					return qualityId - value.QualityId;
				}
				value = config.Value;
				int qualityId2 = value.QualityId;
				value = config2.Value;
				return qualityId2 - value.QualityId;
			});
		}
		foreach (int item in giftItemGroupById)
		{
			int num = InventoryModel.Instance.GetItemCountByConfigId(item) - (usedItemMap?.GetValueOrDefault(item, 0) ?? 0);
			if (num > 0)
			{
				int giftInnerCount = GetGiftInnerCount(item, itemId);
				int val = (int)Math.Ceiling((double)count / (double)giftInnerCount);
				val = Math.Min(val, num);
				list.Add(new IComposeItemData
				{
					ItemId = item,
					RequiredNum = val
				});
				count -= val * giftInnerCount;
				if (count <= 0)
				{
					return list;
				}
			}
		}
		return list;
	}

	public int GetGiftInnerCount(int giftItemId, int targetItemId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		GiftPackageConfig instance = GiftPackageConfig.Instance;
		ItemInfo value = ItemConfig.Instance.GetConfig(giftItemId).Value;
		DicIntInt value2 = value.Parameters(0).Value;
		Nullable giftPackageConfig = instance.GetGiftPackageConfig(value2.Value);
		int? num;
		if (!giftPackageConfig.HasValue)
		{
			num = null;
		}
		else
		{
			GiftPackage valueOrDefault = giftPackageConfig.GetValueOrDefault();
			num = valueOrDefault.GetContent(targetItemId);
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	public int GetMaxCreateCount(int itemId, bool useGift)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId);
		if (!synthesisFormulaByItemId.HasValue)
		{
			if (!useGift)
			{
				return 0;
			}
			return GetMaxGiftExchangeCount(itemId);
		}
		SynthesisFormula value = synthesisFormulaByItemId.Value;
		if (value.FormulaType == 3)
		{
			return GetMaxCreateCountPurification(itemId, useGift);
		}
		return GetMaxCreateCountNormal(itemId, useGift);
	}

	public List<IComposeItemData>? CalcComposeList(int itemId, int count, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaByItemId = ComposeConfig.Instance.GetSynthesisFormulaByItemId(itemId);
		if (!synthesisFormulaByItemId.HasValue)
		{
			if (!useGift)
			{
				return null;
			}
			return CalcGiftExchangeList(itemId, count, null, usedItemMap);
		}
		SynthesisFormula value = synthesisFormulaByItemId.Value;
		if (value.FormulaType == 3)
		{
			return CalcMaterialListPurification(itemId, count, useGift, usedItemMap);
		}
		return CalcMaterialListNormal(itemId, count, useGift, usedItemMap);
	}

	public List<IComposePopupGridItemData> CalcComposeListAll(List<ISelectedData> selectedItemList, bool useGift)
	{
		List<IComposePopupGridItemData> list = new List<IComposePopupGridItemData>(selectedItemList.Count);
		for (int i = 0; i < selectedItemList.Count; i++)
		{
			list.Add(null);
		}
		Dictionary<int, int> usedItemMap = new Dictionary<int, int>();
		List<int> list2 = new List<int>();
		for (int j = 0; j < selectedItemList.Count; j++)
		{
			list2.Add(j);
		}
		list2.Sort((int a, int b) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ItemConfig.Instance.GetConfig(selectedItemList[a].ItemId);
			int num3;
			ItemInfo valueOrDefault3;
			if (!config.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault3 = config.GetValueOrDefault();
				num3 = valueOrDefault3.QualityId;
			}
			config = ItemConfig.Instance.GetConfig(selectedItemList[b].ItemId);
			int num4;
			if (!config.HasValue)
			{
				num4 = 0;
			}
			else
			{
				valueOrDefault3 = config.GetValueOrDefault();
				num4 = valueOrDefault3.QualityId;
			}
			int num5 = num4;
			return num3 - num5;
		});
		foreach (int item in list2)
		{
			ISelectedData selectedData = selectedItemList[item];
			int valueOrDefault = usedItemMap.GetValueOrDefault(selectedData.ItemId, 0);
			int num = selectedData.Count - selectedData.SelectedCount + valueOrDefault;
			IComposePopupGridItemData composePopupGridItemData = null;
			if (num <= 0)
			{
				composePopupGridItemData = new IComposePopupGridItemData
				{
					Item = selectedData,
					State = EGridState.Enough
				};
			}
			else
			{
				composePopupGridItemData = (ComposeConfig.Instance.GetSynthesisFormulaByItemId(selectedData.ItemId).HasValue ? HandleFormulaMaterial(selectedData, useGift, usedItemMap) : HandleNonFormulaMaterial(selectedData, useGift, usedItemMap));
			}
			composePopupGridItemData.UsedCount = valueOrDefault;
			list[item] = composePopupGridItemData;
			if (composePopupGridItemData.State != EGridState.NotEnough)
			{
				int num2 = Math.Min(selectedData.Count, Math.Max(0, selectedData.SelectedCount - valueOrDefault));
				if (num2 > 0)
				{
					int valueOrDefault2 = usedItemMap.GetValueOrDefault(selectedData.ItemId, 0);
					usedItemMap[selectedData.ItemId] = valueOrDefault2 + num2;
				}
				composePopupGridItemData.ComposeList?.ForEach((ISelectedData item) =>
				{
					int valueOrDefault3 = usedItemMap.GetValueOrDefault(item.ItemId, 0);
					usedItemMap[item.ItemId] = valueOrDefault3 + item.Count;
				});
			}
		}
		return list;
	}

	private IComposePopupGridItemData HandleFormulaMaterial(ISelectedData selectedItem, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		int num = usedItemMap?.GetValueOrDefault(selectedItem.ItemId, 0) ?? 0;
		int num2 = selectedItem.Count - selectedItem.SelectedCount + num;
		if (num2 <= 0)
		{
			return new IComposePopupGridItemData
			{
				Item = selectedItem,
				State = EGridState.Enough,
				UsedCount = num
			};
		}
		if (useGift)
		{
			List<IComposeItemData> list = CalcComposeList(selectedItem.ItemId, num2, useGift: true, usedItemMap);
			if (list != null && list.Count > 0)
			{
				return new IComposePopupGridItemData
				{
					Item = selectedItem,
					State = EGridState.Purification,
					ComposeList = ConvertToSelectedData(list)
				};
			}
		}
		List<IComposeItemData> list2 = CalcComposeList(selectedItem.ItemId, num2, useGift: false, usedItemMap);
		if (list2 != null && list2.Count > 0)
		{
			return new IComposePopupGridItemData
			{
				Item = selectedItem,
				State = EGridState.Purification,
				ComposeList = ConvertToSelectedData(list2)
			};
		}
		List<ISelectedData> exchangeItemDataList = GetExchangeItemDataList(selectedItem.ItemId, num2, usedItemMap);
		if (exchangeItemDataList != null)
		{
			return new IComposePopupGridItemData
			{
				Item = selectedItem,
				State = EGridState.Exchange,
				ComposeList = exchangeItemDataList
			};
		}
		return new IComposePopupGridItemData
		{
			Item = selectedItem,
			State = EGridState.NotEnough
		};
	}

	private IComposePopupGridItemData HandleNonFormulaMaterial(ISelectedData selectedItem, bool useGift, Dictionary<int, int>? usedItemMap = null)
	{
		int num = usedItemMap?.GetValueOrDefault(selectedItem.ItemId, 0) ?? 0;
		int num2 = selectedItem.Count - selectedItem.SelectedCount + num;
		if (useGift)
		{
			int maxGiftExchangeCount = GetMaxGiftExchangeCount(selectedItem.ItemId, usedItemMap);
			List<IComposeItemData> list = null;
			list = ((selectedItem.ItemId != 2) ? CalcGiftExchangeList(selectedItem.ItemId, num2, null, usedItemMap) : CalcGiftExchangeList(selectedItem.ItemId, num2, true, usedItemMap));
			if (list != null && list.Count > 0 && maxGiftExchangeCount >= num2)
			{
				return new IComposePopupGridItemData
				{
					Item = selectedItem,
					State = EGridState.Purification,
					ComposeList = ConvertToSelectedData(list)
				};
			}
		}
		List<ISelectedData> exchangeItemDataList = GetExchangeItemDataList(selectedItem.ItemId, num2, usedItemMap);
		if (exchangeItemDataList != null)
		{
			return new IComposePopupGridItemData
			{
				Item = selectedItem,
				State = EGridState.Exchange,
				ComposeList = exchangeItemDataList
			};
		}
		return new IComposePopupGridItemData
		{
			Item = selectedItem,
			State = EGridState.NotEnough
		};
	}

	public (EComposeCheckResult Result, List<IComposePopupGridItemData> GridDataList) CheckComposeResult(List<ISelectedData> selectedItemList, bool useGift, bool ignoreEnough = false)
	{
		List<IComposePopupGridItemData> list = CalcComposeListAll(selectedItemList, useGift);
		bool flag = true;
		bool flag2 = false;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (IComposePopupGridItemData item in list)
		{
			switch (item.State)
			{
			case EGridState.Purification:
				flag2 = true;
				break;
			case EGridState.Exchange:
				flag2 = true;
				flag = false;
				break;
			case EGridState.NotEnough:
				flag = false;
				break;
			case EGridState.Enough:
				if (!ignoreEnough)
				{
					flag2 = true;
				}
				break;
			}
			if (item.ComposeList == null)
			{
				continue;
			}
			foreach (ISelectedData compose in item.ComposeList)
			{
				int valueOrDefault = dictionary.GetValueOrDefault(compose.ItemId, 0);
				dictionary[compose.ItemId] = valueOrDefault + compose.Count;
			}
		}
		EComposeCheckResult? eComposeCheckResult = null;
		if (!flag2)
		{
			eComposeCheckResult = EComposeCheckResult.CannotCompose;
		}
		else
		{
			bool flag3 = true;
			foreach (var (itemConfigId, num3) in dictionary)
			{
				if (InventoryModel.Instance.GetItemCountByConfigId(itemConfigId) < num3)
				{
					flag3 = false;
					break;
				}
			}
			eComposeCheckResult = ((!(flag3 & flag)) ? new EComposeCheckResult?(EComposeCheckResult.CanComposePartial) : new EComposeCheckResult?(EComposeCheckResult.CanComposeAll));
		}
		return (Result: eComposeCheckResult.Value, GridDataList: list);
	}

	public bool CheckOpenResult(List<ISelectedData> selectedData)
	{
		if (CheckComposeResult(selectedData, useGift: true, ignoreEnough: true).Result == EComposeCheckResult.CannotCompose)
		{
			return false;
		}
		return true;
	}

	public bool IsComposeGiftShouldShow(List<ISelectedData> selectedData)
	{
		List<IComposePopupGridItemData> list = CalcComposeListAll(selectedData, useGift: false);
		List<IComposePopupGridItemData> list2 = CalcComposeListAll(selectedData, useGift: true);
		int num = Math.Min(list.Count, list2.Count);
		for (int i = 0; i < num; i++)
		{
			EGridState state = list[i].State;
			EGridState state2 = list2[i].State;
			bool num2 = state == EGridState.NotEnough || state == EGridState.Exchange;
			bool flag = state2 == EGridState.Purification || state2 == EGridState.Enough;
			if (num2 & flag)
			{
				return true;
			}
		}
		return false;
	}

	private void AccumulateUsedMap(Dictionary<int, int> map, List<IComposeItemData> items)
	{
		foreach (IComposeItemData item in items)
		{
			map[item.ItemId] = map.GetValueOrDefault(item.ItemId, 0) + item.RequiredNum;
		}
	}

	private List<IComposeItemData> MergeDuplicateItems(List<IComposeItemData> items)
	{
		Dictionary<int, IComposeItemData> dictionary = new Dictionary<int, IComposeItemData>();
		List<IComposeItemData> list = new List<IComposeItemData>();
		foreach (IComposeItemData item in items)
		{
			if (dictionary.TryGetValue(item.ItemId, out var value))
			{
				value.RequiredNum += item.RequiredNum;
				continue;
			}
			dictionary[item.ItemId] = item;
			list.Add(item);
		}
		return list;
	}

	public List<ISelectedData> MergeDuplicateSelectedData(List<ISelectedData> items)
	{
		Dictionary<int, ISelectedData> dictionary = new Dictionary<int, ISelectedData>();
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (ISelectedData item in items)
		{
			if (dictionary.TryGetValue(item.ItemId, out var value))
			{
				value.Count += item.Count;
				continue;
			}
			dictionary[item.ItemId] = item;
			list.Add(item);
		}
		return list;
	}

	public List<ISelectedData> ConvertToSelectedData(List<IComposeItemData> data)
	{
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (IComposeItemData datum in data)
		{
			list.Add(new SelectedData
			{
				ItemId = datum.ItemId,
				IncId = 0,
				Count = datum.RequiredNum,
				SelectedCount = InventoryModel.Instance.GetItemCountByConfigId(datum.ItemId)
			});
		}
		return list;
	}

	public static ComposePopupModel GetOrCreateInstance()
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
		_Instance = new ComposePopupModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComposePopupModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
