using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public static class DangoBrawlStarUtil
{
	public static void RefreshStarFillByWorldPos(IReadOnlyList<DangoBrawlGeneralStar> stars, IDangoBrawlBagDropZoneExtra? bagExtra, ActivityDangoBrawlData? actData, int selfUid)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = bagExtra?.GetGridContainer();
		if (val == null || !((UnrealObject)val).IsValid() || actData?.BagpackData == null)
		{
			foreach (DangoBrawlGeneralStar star in stars)
			{
				star.SetStarVisible(val: false);
			}
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = false;
		DangoBrawlItemBase dangoBrawlItemBase = (DangoBrawlItemBase)(((object)actData.BagpackData.GetItem(selfUid)) ?? ((object)actData.BenchData?.GetItem(selfUid)));
		DangoBrawlItem value;
		if (dangoBrawlItemBase != null)
		{
			Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(dangoBrawlItemBase.MyConfigId);
			if (dangoBrawlItemById.HasValue)
			{
				value = dangoBrawlItemById.Value;
				flag = value.EffectNoSameItem;
				int num = 0;
				while (true)
				{
					int num2 = num;
					value = dangoBrawlItemById.Value;
					if (num2 >= value.EffectItemTagLength)
					{
						break;
					}
					value = dangoBrawlItemById.Value;
					hashSet.Add(value.EffectItemTag(num));
					num++;
				}
			}
		}
		FVector lGUISpaceAbsolutePosition = val.GetLGUISpaceAbsolutePosition();
		int num3 = 136;
		List<(int, PanelPos, int)> list = new List<(int, PanelPos, int)>(stars.Count);
		for (int i = 0; i < stars.Count; i++)
		{
			UUIItem rootItem = stars[i].GetRootItem();
			if (rootItem != null && ((UnrealObject)rootItem).IsValid())
			{
				FVector lGUISpaceAbsolutePosition2 = rootItem.GetLGUISpaceAbsolutePosition();
				float num4 = (lGUISpaceAbsolutePosition2.X - lGUISpaceAbsolutePosition.X) / (float)num3;
				float num5 = (lGUISpaceAbsolutePosition.Y - lGUISpaceAbsolutePosition2.Y) / (float)num3;
				int colIndex = (int)Math.Round(num4);
				int rowIndex = (int)Math.Round(num5);
				PanelPos panelPos = new PanelPos(rowIndex, colIndex);
				int bagItemIdAt = actData.BagpackData.GetBagItemIdAt(panelPos);
				list.Add((i, panelPos, bagItemIdAt));
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<int> hashSet3 = new HashSet<int>();
		HashSet<int> hashSet4 = new HashSet<int>();
		List<(int, PanelPos, int)> list2 = new List<(int, PanelPos, int)>(list);
		list2.Sort(((int Idx, PanelPos Pos, int Uid) a, (int Idx, PanelPos Pos, int Uid) b) =>
		{
			int num9 = a.Pos.RowIndex.CompareTo(b.Pos.RowIndex);
			if (num9 != 0)
			{
				return num9;
			}
			num9 = a.Pos.ColIndex.CompareTo(b.Pos.ColIndex);
			return (num9 == 0) ? a.Idx.CompareTo(b.Idx) : num9;
		});
		foreach (var item2 in list2)
		{
			if (item2.Item3 == -1 || item2.Item3 == selfUid || !hashSet3.Add(item2.Item3))
			{
				continue;
			}
			DangoBrawlBackpackItemData item = actData.BagpackData.GetItem(item2.Item3);
			if (item == null)
			{
				continue;
			}
			Nullable dangoBrawlItemById2 = DangoBrawlConfig.Instance.GetDangoBrawlItemById(item.MyConfigId);
			if (!dangoBrawlItemById2.HasValue)
			{
				continue;
			}
			bool flag2 = false;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				value = dangoBrawlItemById2.Value;
				if (num7 >= value.ItemTagsLength)
				{
					break;
				}
				value = dangoBrawlItemById2.Value;
				if (hashSet.Contains(value.ItemTags(num6)))
				{
					flag2 = true;
					break;
				}
				num6++;
			}
			if (flag2 && (!flag || hashSet4.Add(item.MyConfigId)))
			{
				hashSet2.Add(item2.Item1);
			}
		}
		for (int num8 = 0; num8 < stars.Count; num8++)
		{
			stars[num8].SetStarVisible(hashSet2.Contains(num8));
		}
	}

	public static void RefreshStarFillByOutLayout(IReadOnlyList<DangoBrawlGeneralStar> stars, IReadOnlyList<PanelPos> starAbsPosList, DangoBrawlOutBackpackItemData selfItem, IReadOnlyList<DangoBrawlOutBackpackItemData> allItems)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		if (stars.Count == 0 || starAbsPosList.Count == 0)
		{
			foreach (DangoBrawlGeneralStar star in stars)
			{
				star.SetStarVisible(val: false);
			}
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = false;
		Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(selfItem.MyConfigId);
		DangoBrawlItem value;
		if (dangoBrawlItemById.HasValue)
		{
			value = dangoBrawlItemById.Value;
			flag = value.EffectNoSameItem;
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = dangoBrawlItemById.Value;
				if (num2 >= value.EffectItemTagLength)
				{
					break;
				}
				value = dangoBrawlItemById.Value;
				hashSet.Add(value.EffectItemTag(num));
				num++;
			}
		}
		int num3 = FindOutItemIndex(allItems, selfItem);
		Dictionary<(int, int), int> dictionary = new Dictionary<(int, int), int>();
		for (int i = 0; i < allItems.Count; i++)
		{
			DangoBrawlOutBackpackItemData dangoBrawlOutBackpackItemData = allItems[i];
			if (dangoBrawlOutBackpackItemData.MyTemplateType == EDangoBrawlTemplateType.Item)
			{
				PanelPos leftTopPos = dangoBrawlOutBackpackItemData.LeftTopPos;
				PanelPos[] panelPosList = dangoBrawlOutBackpackItemData.PanelPosList;
				for (int j = 0; j < panelPosList.Length; j++)
				{
					PanelPos panelPos = panelPosList[j];
					dictionary[(leftTopPos.RowIndex + panelPos.RowIndex, leftTopPos.ColIndex + panelPos.ColIndex)] = i;
				}
			}
		}
		List<(int, PanelPos, int)> list = new List<(int, PanelPos, int)>(starAbsPosList.Count);
		for (int k = 0; k < starAbsPosList.Count; k++)
		{
			PanelPos item = starAbsPosList[k];
			int item2 = (dictionary.TryGetValue((item.RowIndex, item.ColIndex), out var value2) ? value2 : (-1));
			list.Add((k, item, item2));
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<int> hashSet3 = new HashSet<int>();
		HashSet<int> hashSet4 = new HashSet<int>();
		List<(int, PanelPos, int)> list2 = new List<(int, PanelPos, int)>(list);
		list2.Sort(((int Idx, PanelPos Pos, int ItemIdx) a, (int Idx, PanelPos Pos, int ItemIdx) b) =>
		{
			int num7 = a.Pos.RowIndex.CompareTo(b.Pos.RowIndex);
			if (num7 != 0)
			{
				return num7;
			}
			num7 = a.Pos.ColIndex.CompareTo(b.Pos.ColIndex);
			return (num7 == 0) ? a.Idx.CompareTo(b.Idx) : num7;
		});
		foreach (var item3 in list2)
		{
			if (item3.Item3 < 0 || item3.Item3 == num3 || !hashSet3.Add(item3.Item3))
			{
				continue;
			}
			DangoBrawlOutBackpackItemData dangoBrawlOutBackpackItemData2 = allItems[item3.Item3];
			Nullable dangoBrawlItemById2 = DangoBrawlConfig.Instance.GetDangoBrawlItemById(dangoBrawlOutBackpackItemData2.MyConfigId);
			if (!dangoBrawlItemById2.HasValue)
			{
				continue;
			}
			bool flag2 = false;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				value = dangoBrawlItemById2.Value;
				if (num5 >= value.ItemTagsLength)
				{
					break;
				}
				value = dangoBrawlItemById2.Value;
				if (hashSet.Contains(value.ItemTags(num4)))
				{
					flag2 = true;
					break;
				}
				num4++;
			}
			if (flag2 && (!flag || hashSet4.Add(dangoBrawlOutBackpackItemData2.MyConfigId)))
			{
				hashSet2.Add(item3.Item1);
			}
		}
		for (int num6 = 0; num6 < stars.Count; num6++)
		{
			stars[num6].SetStarVisible(hashSet2.Contains(num6));
		}
	}

	private static int FindOutItemIndex(IReadOnlyList<DangoBrawlOutBackpackItemData> allItems, DangoBrawlOutBackpackItemData selfItem)
	{
		for (int i = 0; i < allItems.Count; i++)
		{
			DangoBrawlOutBackpackItemData dangoBrawlOutBackpackItemData = allItems[i];
			if (dangoBrawlOutBackpackItemData == selfItem)
			{
				return i;
			}
			if (dangoBrawlOutBackpackItemData.MyConfigId == selfItem.MyConfigId && dangoBrawlOutBackpackItemData.LeftTopPos.RowIndex == selfItem.LeftTopPos.RowIndex && dangoBrawlOutBackpackItemData.LeftTopPos.ColIndex == selfItem.LeftTopPos.ColIndex)
			{
				return i;
			}
		}
		return -1;
	}
}
