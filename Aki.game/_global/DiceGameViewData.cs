using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class DiceGameViewData
{
	public int ActivityId { get; }

	public DiceGameRankSnapshot? RankInfo { get; }

	public IReadOnlyList<DiceGameDiceSnapshot> DiceList { get; }

	public IReadOnlyList<DiceGameBadgeSnapshot> BadgeList { get; }

	public IReadOnlyList<DiceGameCoreBadgeSnapshot> CoreBadges { get; }

	public IReadOnlyList<int> UnlockDiceConfig { get; }

	public IReadOnlyList<int> UnlockBadgeConfig { get; }

	public IReadOnlyList<int> UnlockCoreBadgeConfig { get; }

	public IReadOnlyList<int> UnlockWeather { get; }

	public IReadOnlyList<DiceGameLoadoutSnapshot> Loadouts { get; }

	public int CurLoadoutIndex { get; }

	public IReadOnlyList<DiceGameNpcSnapshot> NpcList { get; }

	public IReadOnlyList<int> ObtainableCoreBadgeIds { get; }

	public int UnfinishedMatchInsId { get; }

	public int LossFunds { get; }

	public DiceGameViewData(DiceGameActivityData activityInfo)
	{
		ActivityId = activityInfo.ActivityId;
		RankInfo = ((activityInfo.RankInfo == null) ? null : new DiceGameRankSnapshot(activityInfo.RankInfo));
		DiceList = CopyList((IEnumerable<DiceGameDiceInfo>)activityInfo.DiceList, (DiceGameDiceInfo dice) => new DiceGameDiceSnapshot(dice));
		BadgeList = CopyList((IEnumerable<DiceGameBadgeInfo>)activityInfo.BadgeList, (DiceGameBadgeInfo badge) => new DiceGameBadgeSnapshot(badge));
		CoreBadges = CopyList((IEnumerable<DiceGameCoreBadgeInfo>)activityInfo.CoreBadges, (DiceGameCoreBadgeInfo coreBadge) => new DiceGameCoreBadgeSnapshot(coreBadge));
		UnlockDiceConfig = new List<int>((IEnumerable<int>)activityInfo.UnlockDiceConfig);
		UnlockBadgeConfig = new List<int>((IEnumerable<int>)activityInfo.UnlockBadgeConfig);
		UnlockCoreBadgeConfig = new List<int>((IEnumerable<int>)activityInfo.UnlockCoreBadgeConfig);
		UnlockWeather = new List<int>((IEnumerable<int>)activityInfo.UnlockWeather);
		Loadouts = CopyList((IEnumerable<DiceGameLoadout>)activityInfo.Loadouts, (DiceGameLoadout loadout) => new DiceGameLoadoutSnapshot(loadout));
		CurLoadoutIndex = activityInfo.CurLoadoutIndex;
		NpcList = CopyList((IEnumerable<DiceGameNpcEntry>)activityInfo.NpcList, (DiceGameNpcEntry npc) => new DiceGameNpcSnapshot(npc));
		ObtainableCoreBadgeIds = CollectObtainableCoreBadgeIds(ActivityId);
		UnfinishedMatchInsId = activityInfo.UnfinishedMatchInsId;
		LossFunds = activityInfo.LossFunds;
	}

	private DiceGameViewData(DiceGameViewData source, DiceGameRankSnapshot? rankInfo, IReadOnlyList<DiceGameDiceSnapshot> diceList, IReadOnlyList<DiceGameBadgeSnapshot> badgeList, IReadOnlyList<DiceGameCoreBadgeSnapshot> coreBadges, IReadOnlyList<int> unlockDiceConfig, IReadOnlyList<int> unlockBadgeConfig, IReadOnlyList<int> unlockCoreBadgeConfig, IReadOnlyList<int> unlockWeather, IReadOnlyList<DiceGameNpcSnapshot> npcList, int unfinishedMatchInsId, int lossFunds)
	{
		ActivityId = source.ActivityId;
		RankInfo = rankInfo;
		DiceList = diceList;
		BadgeList = badgeList;
		CoreBadges = coreBadges;
		UnlockDiceConfig = unlockDiceConfig;
		UnlockBadgeConfig = unlockBadgeConfig;
		UnlockCoreBadgeConfig = unlockCoreBadgeConfig;
		UnlockWeather = unlockWeather;
		Loadouts = source.Loadouts;
		CurLoadoutIndex = source.CurLoadoutIndex;
		NpcList = npcList;
		ObtainableCoreBadgeIds = source.ObtainableCoreBadgeIds;
		UnfinishedMatchInsId = unfinishedMatchInsId;
		LossFunds = lossFunds;
	}

	internal DiceGameViewData WithRank(DiceGameRankInfo rankInfo)
	{
		DiceGameRankSnapshot diceGameRankSnapshot = new DiceGameRankSnapshot(rankInfo);
		IReadOnlyList<DiceGameCoreBadgeSnapshot> coreBadges = null;
		if (diceGameRankSnapshot.RankLevel != (RankInfo?.RankLevel ?? 0) && CoreBadges.Count > 0)
		{
			List<DiceGameCoreBadgeSnapshot> list = new List<DiceGameCoreBadgeSnapshot>(CoreBadges.Count);
			foreach (DiceGameCoreBadgeSnapshot coreBadge in CoreBadges)
			{
				int num = DiceGameLoadoutRules.CoreBadgeLevelByRank(coreBadge.Id, diceGameRankSnapshot.RankLevel, ActivityId);
				list.Add(new DiceGameCoreBadgeSnapshot(coreBadge.Id, (num > 0) ? num : coreBadge.Level));
			}
			coreBadges = list;
		}
		return Copy(diceGameRankSnapshot, null, null, coreBadges);
	}

	internal DiceGameViewData WithIllustrate(IEnumerable<int> unlockDiceConfig, IEnumerable<int> unlockBadgeConfig, IEnumerable<int> unlockCoreBadgeConfig, IEnumerable<int> unlockWeather)
	{
		return Copy(null, null, null, null, CopyList(unlockDiceConfig), CopyList(unlockBadgeConfig), CopyList(unlockCoreBadgeConfig), CopyList(unlockWeather));
	}

	internal DiceGameViewData WithNpcUpdates(IEnumerable<DiceGameNpcEntry> updates)
	{
		List<DiceGameNpcSnapshot> list = new List<DiceGameNpcSnapshot>(NpcList);
		foreach (DiceGameNpcEntry update in updates)
		{
			int num = list.FindIndex((DiceGameNpcSnapshot npc) => npc.NpcId == update.NpcId);
			if (num >= 0)
			{
				list[num] = list[num].WithDungeonUpdates((IEnumerable<DiceGameNpcDungeonInfo>)update.DungeonInfo);
			}
			else
			{
				list.Add(new DiceGameNpcSnapshot(update));
			}
		}
		return Copy(null, null, null, null, null, null, null, null, list);
	}

	internal DiceGameViewData WithNpcList(IEnumerable<DiceGameNpcEntry> npcList)
	{
		return Copy(null, null, null, null, null, null, null, null, CopyList(npcList, (DiceGameNpcEntry npc) => new DiceGameNpcSnapshot(npc)));
	}

	internal DiceGameViewData WithItemUpdates(IEnumerable<DiceGameItemUpdateInfo> updates)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected I4, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameDiceSnapshot> list = new List<DiceGameDiceSnapshot>(DiceList);
		List<DiceGameBadgeSnapshot> list2 = new List<DiceGameBadgeSnapshot>(BadgeList);
		List<DiceGameCoreBadgeSnapshot> list3 = new List<DiceGameCoreBadgeSnapshot>(CoreBadges);
		List<int> list4 = CopyList(UnlockDiceConfig);
		List<int> list5 = CopyList(UnlockBadgeConfig);
		List<int> list6 = CopyList(UnlockCoreBadgeConfig);
		List<int> list7 = CopyList(UnlockWeather);
		bool flag = false;
		foreach (DiceGameItemUpdateInfo update in updates)
		{
			int id = update.ConfigId;
			if (id <= 0)
			{
				continue;
			}
			DiceGameItemType itemType = update.ItemType;
			switch ((int)itemType)
			{
			case 0:
			{
				int num4 = list.FindIndex((DiceGameDiceSnapshot dice) => dice.Id == id);
				if (num4 >= 0)
				{
					list[num4] = new DiceGameDiceSnapshot(id, list[num4].Num + update.AddCount);
				}
				else
				{
					list.Add(new DiceGameDiceSnapshot(id, update.AddCount));
				}
				AddUnique(list4, id);
				flag = true;
				break;
			}
			case 2:
				if (!list2.Exists((DiceGameBadgeSnapshot badge) => badge.Id == id))
				{
					list2.Add(new DiceGameBadgeSnapshot(id));
					flag = true;
				}
				flag |= AddUnique(list5, id);
				break;
			case 1:
			{
				Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(id);
				int? num2;
				if (!coreBadge.HasValue)
				{
					num2 = null;
				}
				else
				{
					DiceGameCoreBadge valueOrDefault2 = coreBadge.GetValueOrDefault();
					num2 = valueOrDefault2.ActivityId;
				}
				if (num2 == ActivityId)
				{
					if (!list3.Exists((DiceGameCoreBadgeSnapshot diceGameCoreBadgeSnapshot) => diceGameCoreBadgeSnapshot.Id == id))
					{
						int num3 = DiceGameLoadoutRules.CoreBadgeLevelByRank(id, RankInfo?.RankLevel ?? 0, ActivityId);
						list3.Add(new DiceGameCoreBadgeSnapshot(id, (num3 <= 0) ? 1 : num3));
						flag = true;
					}
					flag |= AddUnique(list6, id);
				}
				break;
			}
			case 3:
			{
				Nullable weather = DiceGameConfig.Instance.GetWeather(id);
				int? num;
				if (!weather.HasValue)
				{
					num = null;
				}
				else
				{
					DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
					num = valueOrDefault.ActivityId;
				}
				if (num == ActivityId)
				{
					flag |= AddUnique(list7, id);
				}
				break;
			}
			}
		}
		if (!flag)
		{
			return this;
		}
		return Copy(null, list, list2, list3, list4, list5, list6, list7);
	}

	internal DiceGameViewData WithUnfinishedMatch(int unfinishedMatchInsId, int lossFunds)
	{
		if (UnfinishedMatchInsId == unfinishedMatchInsId && LossFunds == lossFunds)
		{
			return this;
		}
		return Copy(null, null, null, null, null, null, null, null, null, unfinishedMatchInsId, lossFunds);
	}

	private DiceGameViewData Copy(DiceGameRankSnapshot? rankInfo = null, IReadOnlyList<DiceGameDiceSnapshot>? diceList = null, IReadOnlyList<DiceGameBadgeSnapshot>? badgeList = null, IReadOnlyList<DiceGameCoreBadgeSnapshot>? coreBadges = null, IReadOnlyList<int>? unlockDiceConfig = null, IReadOnlyList<int>? unlockBadgeConfig = null, IReadOnlyList<int>? unlockCoreBadgeConfig = null, IReadOnlyList<int>? unlockWeather = null, IReadOnlyList<DiceGameNpcSnapshot>? npcList = null, int? unfinishedMatchInsId = null, int? lossFunds = null)
	{
		return new DiceGameViewData(this, rankInfo ?? RankInfo, diceList ?? DiceList, badgeList ?? BadgeList, coreBadges ?? CoreBadges, unlockDiceConfig ?? UnlockDiceConfig, unlockBadgeConfig ?? UnlockBadgeConfig, unlockCoreBadgeConfig ?? UnlockCoreBadgeConfig, unlockWeather ?? UnlockWeather, npcList ?? NpcList, unfinishedMatchInsId ?? UnfinishedMatchInsId, lossFunds ?? LossFunds);
	}

	private static bool AddUnique(List<int> list, int id)
	{
		if (list.Contains(id))
		{
			return false;
		}
		list.Add(id);
		return true;
	}

	private static List<int> CollectObtainableCoreBadgeIds(int activityId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (DiceGameCoreBadge coreBadge in DiceGameConfig.Instance.GetCoreBadges(activityId))
		{
			DiceGameCoreBadge current = coreBadge;
			if (current.Obtainable && current.Id > 0)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	private static List<T> CopyList<TProto, T>(IEnumerable<TProto> source, Func<TProto, T> copy)
	{
		List<T> list = new List<T>();
		foreach (TProto item in source)
		{
			list.Add(copy(item));
		}
		return list;
	}

	private static List<T> CopyList<T>(IEnumerable<T> source)
	{
		return new List<T>(source);
	}
}
