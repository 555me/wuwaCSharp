using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLevelInfoList
{
	private readonly GenericLayout<RoverlikeLevelInfoItem, RoverlikeLevelInfoItemData> InfoLayout;

	private List<RoverlikeLevelInfoItemData> LastInfoDataList = new List<RoverlikeLevelInfoItemData>();

	public RoverlikeLevelInfoList(UUIScrollViewWithScrollbarComponent scrollView)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)scrollView).GetContent()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		UUILayoutBase layout = (UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
		InfoLayout = new GenericLayout<RoverlikeLevelInfoItem, RoverlikeLevelInfoItemData>(layout, () => new RoverlikeLevelInfoItem());
	}

	public void RefreshByConfig(Nullable cfg)
	{
		List<RoverlikeLevelInfoItemData> list = BuildInfoDataList(cfg);
		List<int> changedIndexList = DiffInfoDataList(LastInfoDataList, list);
		LastInfoDataList = list;
		InfoLayout.RefreshByData(list, () =>
		{
			PlayInfoItemRefreshAnim(changedIndexList);
		});
	}

	private List<RoverlikeLevelInfoItemData> BuildInfoDataList(Nullable cfg)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		List<RoverlikeLevelInfoItemData> list = new List<RoverlikeLevelInfoItemData>();
		if (!cfg.HasValue)
		{
			return list;
		}
		RoverRogueIns value = cfg.Value;
		list.Add(new RoverlikeLevelInfoItemData
		{
			TextId = value.LevelRoomNumDesc,
			Params = (value.GetLevelRoomNumParamArray() ?? Array.Empty<int>())
		});
		list.Add(new RoverlikeLevelInfoItemData
		{
			TextId = value.LevelMonsterRateDesc,
			Params = (value.GetLevelMonsterRateParamArray() ?? Array.Empty<int>())
		});
		list.Add(new RoverlikeLevelInfoItemData
		{
			TextId = value.LevelRewardRateDesc,
			Params = (value.GetLevelRewardRateParamArray() ?? Array.Empty<int>())
		});
		for (int i = 0; i < value.LevelDetailDescLength; i++)
		{
			Nullable val = value.LevelDetailParam(i);
			RoverlikeLevelInfoItemData roverlikeLevelInfoItemData = new RoverlikeLevelInfoItemData
			{
				TextId = value.LevelDetailDesc(i)
			};
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				IntArray valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.GetArrayIntArray();
			}
			if (obj == null)
			{
				obj = Array.Empty<int>();
			}
			roverlikeLevelInfoItemData.Params = (int[])obj;
			list.Add(roverlikeLevelInfoItemData);
		}
		return list;
	}

	private List<int> DiffInfoDataList(IReadOnlyList<RoverlikeLevelInfoItemData> oldList, IReadOnlyList<RoverlikeLevelInfoItemData> newList)
	{
		List<int> list = new List<int>();
		if (oldList.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < newList.Count; i++)
		{
			RoverlikeLevelInfoItemData roverlikeLevelInfoItemData = newList[i];
			RoverlikeLevelInfoItemData roverlikeLevelInfoItemData2 = ((i < oldList.Count) ? oldList[i] : null);
			if (roverlikeLevelInfoItemData2 == null || roverlikeLevelInfoItemData2.TextId != roverlikeLevelInfoItemData.TextId || !IsNumberArrayEqual(roverlikeLevelInfoItemData2.Params, roverlikeLevelInfoItemData.Params))
			{
				list.Add(i);
			}
		}
		return list;
	}

	private bool IsNumberArrayEqual(IReadOnlyList<int> a, IReadOnlyList<int> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	private void PlayInfoItemRefreshAnim(IReadOnlyList<int> changedIndexList)
	{
		foreach (int changedIndex in changedIndexList)
		{
			InfoLayout.GetLayoutItemByIndex(changedIndex)?.PlayRefreshAnim();
		}
	}
}
