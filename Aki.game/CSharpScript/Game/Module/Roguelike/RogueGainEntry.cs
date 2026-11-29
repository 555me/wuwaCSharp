using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueGainEntry
{
	public Nullable RoguelikeGainDataType;

	public int ConfigId;

	public int IncId;

	public Dictionary<int, int>? ElementDict;

	public List<AffixEntry>? AffixEntryList;

	public int OriginalPrice;

	public int? CurrentPrice;

	public int? Index;

	public int ShopItemCoinId;

	public bool? IsSell;

	public bool IsSelect;

	public bool IsNew;

	public int Discounted;

	public int Cost;

	public int? BindId;

	public int RestCount;

	public bool IsValid;

	public RogueGainEntry()
	{
	}

	public RogueGainEntry(RogueGainEntry rogueGainEntry, int? bindId = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		BindId = bindId;
		RoguelikeGainDataType = rogueGainEntry.Type;
		ConfigId = rogueGainEntry.ConfigId;
		Index = rogueGainEntry.Index;
		IncId = rogueGainEntry.IncId;
		IsSell = rogueGainEntry.IsSell;
		ElementDict = new Dictionary<int, int>();
		IsSelect = rogueGainEntry.IsSelect;
		IsNew = rogueGainEntry.IsNew;
		Cost = rogueGainEntry.Cost;
		RestCount = rogueGainEntry.RestCount;
		IsValid = rogueGainEntry.IsValid;
		if (rogueGainEntry.ElementDict != null)
		{
			foreach (KeyValuePair<int, int> item in rogueGainEntry.ElementDict)
			{
				int value = item.Value;
				if (value != 0)
				{
					ElementDict.Add(item.Key, value);
				}
			}
		}
		if (rogueGainEntry.AffixEntryList == null)
		{
			return;
		}
		AffixEntryList = new List<AffixEntry>();
		foreach (AffixEntry affixEntry in rogueGainEntry.AffixEntryList)
		{
			AffixEntryList.Add(new AffixEntry(affixEntry));
		}
		if (rogueGainEntry.DiscountInfo == null)
		{
			return;
		}
		if (rogueGainEntry.DiscountInfo.BuffPrice != null)
		{
			foreach (KeyValuePair<int, int> item2 in rogueGainEntry.DiscountInfo.BuffPrice)
			{
				ShopItemCoinId = item2.Key;
				OriginalPrice = item2.Value;
			}
		}
		CurrentPrice = OriginalPrice - (int)Math.Floor((double)(OriginalPrice * rogueGainEntry.DiscountInfo.Discounted) * 0.01);
		Discounted = rogueGainEntry.DiscountInfo.Discounted;
	}

	public List<ElementInfo> GetSortElementInfoArrayByCount(bool bIgnoreTotal = false)
	{
		int num = 9;
		List<ElementInfo> list = new List<ElementInfo>();
		if (ElementDict != null)
		{
			foreach (KeyValuePair<int, int> item in ElementDict)
			{
				int key = item.Key;
				int value = item.Value;
				if (!bIgnoreTotal || key != num)
				{
					list.Add(new ElementInfo(key, value));
				}
			}
		}
		list.Sort((ElementInfo a, ElementInfo b) => b.Count - a.Count);
		return list;
	}

	public bool IsDiscounted()
	{
		return CurrentPrice != OriginalPrice;
	}
}
