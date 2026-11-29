using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Roguelike;

public class AffixEntry
{
	public int? Id;

	public bool? IsUnlock;

	public readonly Dictionary<int, int> ElementDict;

	public AffixEntry(AffixEntry affixEntry)
	{
		Id = affixEntry.Id;
		IsUnlock = affixEntry.IsUnlock;
		ElementDict = new Dictionary<int, int>();
		if (affixEntry.ElementDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in affixEntry.ElementDict)
		{
			int value = item.Value;
			if (value != 0)
			{
				ElementDict.Add(item.Key, value);
			}
		}
	}

	public List<ElementInfo> GetSortElementInfoArrayByCount(bool bIgnoreTotal = false)
	{
		int num = 9;
		List<ElementInfo> list = new List<ElementInfo>();
		foreach (KeyValuePair<int, int> item in ElementDict)
		{
			int key = item.Key;
			int value = item.Value;
			if (!bIgnoreTotal || key != num)
			{
				list.Add(new ElementInfo(key, value));
			}
		}
		list.Sort((ElementInfo a, ElementInfo b) => b.Count - a.Count);
		return list;
	}

	public string GetAffixDesc()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoguelikeConfig.Instance?.GetRogueAffixConfig(Id.Value);
		RoguelikeModel instance = RoguelikeModel.Instance;
		object obj;
		RogueAffix valueOrDefault;
		if (instance == null || instance.GetDescModel() != EDescModel.SIMPLE)
		{
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.AffixDesc;
			}
			if (obj == null)
			{
				return "";
			}
		}
		else
		{
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.AffixDescSimple;
			}
			if (obj == null)
			{
				obj = "";
			}
		}
		return (string)obj;
	}
}
