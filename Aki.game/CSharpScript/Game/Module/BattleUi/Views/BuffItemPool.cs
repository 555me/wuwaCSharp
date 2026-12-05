using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BuffItemPool
{
	private readonly List<BuffItem> CommonBuffItemList = new List<BuffItem>();

	private readonly List<QuickHackBuffItem> QuickHackBuffItemList = new List<QuickHackBuffItem>();

	public void Clear()
	{
		foreach (BuffItem commonBuffItem in CommonBuffItemList)
		{
			commonBuffItem.DestroyCompatible();
		}
		CommonBuffItemList.Clear();
		foreach (QuickHackBuffItem quickHackBuffItem in QuickHackBuffItemList)
		{
			quickHackBuffItem.DestroyCompatible();
		}
		QuickHackBuffItemList.Clear();
	}

	public BuffItemBase GetBuffItem(USceneComponent parentItem, Nullable cueConfig)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (cueConfig.HasValue)
		{
			GameplayCue value = cueConfig.Value;
			if (value.CueType == 37)
			{
				BuffItemBase buffItemBase = NewCustomStyleBuffItem(parentItem, cueConfig.Value);
				if (buffItemBase != null)
				{
					return buffItemBase;
				}
			}
		}
		return NewCommonBuffItem(parentItem);
	}

	public void RecycleBuffItem(BuffItemBase buffItem)
	{
		if (buffItem is BuffItem item)
		{
			CommonBuffItemList.Add(item);
		}
		else if (buffItem is QuickHackBuffItem item2)
		{
			QuickHackBuffItemList.Add(item2);
		}
	}

	private BuffItem NewCommonBuffItem(USceneComponent parentItem)
	{
		if (CommonBuffItemList.Count > 0)
		{
			BuffItem result = CommonBuffItemList[CommonBuffItemList.Count - 1];
			CommonBuffItemList.RemoveAt(CommonBuffItemList.Count - 1);
			return result;
		}
		return new BuffItem(parentItem);
	}

	private BuffItemBase? NewCustomStyleBuffItem(USceneComponent parentItem, GameplayCue cueConfig)
	{
		if (cueConfig.ParametersLength > 0 && int.Parse(cueConfig.Parameters(0)) == 0)
		{
			return NewQuickHackBuffItem(parentItem);
		}
		return null;
	}

	private QuickHackBuffItem NewQuickHackBuffItem(USceneComponent parentItem)
	{
		if (QuickHackBuffItemList.Count > 0)
		{
			QuickHackBuffItem result = QuickHackBuffItemList[QuickHackBuffItemList.Count - 1];
			QuickHackBuffItemList.RemoveAt(QuickHackBuffItemList.Count - 1);
			return result;
		}
		return new QuickHackBuffItem(parentItem);
	}
}
