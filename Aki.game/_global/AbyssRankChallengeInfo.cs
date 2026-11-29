using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssRankChallengeInfo
{
	private readonly Dictionary<int, bool> ChallengeAnonymousMap = new Dictionary<int, bool>();

	private readonly Dictionary<int, List<AbyssChallengeInfo>> AllMultiPassDataMap = new Dictionary<int, List<AbyssChallengeInfo>>();

	private readonly Dictionary<int, AbyssChallengeInfo> AllOwnSinglePassDataMap = new Dictionary<int, AbyssChallengeInfo>();

	private readonly Dictionary<int, List<AbyssChallengeInfo>> AllSinglePassDataMap = new Dictionary<int, List<AbyssChallengeInfo>>();

	private readonly Dictionary<int, AbyssChallengeInfo> AllOwnMultiPassData = new Dictionary<int, AbyssChallengeInfo>();

	private readonly List<AbyssChallengeInfo> SinglePassDataList = new List<AbyssChallengeInfo>();

	private readonly List<AbyssChallengeInfo> MultiPassDataList = new List<AbyssChallengeInfo>();

	private AbyssChallengeInfo[] FriendRankList = Array.Empty<AbyssChallengeInfo>();

	private AbyssChallengeInfo[] SelfRankInfo = Array.Empty<AbyssChallengeInfo>();

	private AbyssChallengeInfo OwnSinglePassData;

	private AbyssChallengeInfo OwnMultiPassData;

	public void SetIsOpenAnonymousName(int challengeId, bool isOpen)
	{
		ChallengeAnonymousMap[challengeId] = isOpen;
		if (AllMultiPassDataMap.TryGetValue(challengeId, out List<AbyssChallengeInfo> value))
		{
			foreach (AbyssChallengeInfo item in value)
			{
				item.SetNameMode(isOpen);
			}
		}
		if (!AllSinglePassDataMap.TryGetValue(challengeId, out List<AbyssChallengeInfo> value2))
		{
			return;
		}
		foreach (AbyssChallengeInfo item2 in value2)
		{
			item2.SetNameMode(isOpen);
		}
	}

	public void OnSelfRankInfoUpdate(AbyssSelfPassResponse data)
	{
		RemoveAllSelfPassData(AllSinglePassDataMap);
		RemoveAllSelfPassData(AllMultiPassDataMap);
		if (data.SelfPassData.Count == 0)
		{
			return;
		}
		SelfRankInfo = Array.Empty<AbyssChallengeInfo>();
		List<AbyssChallengeInfo> list = new List<AbyssChallengeInfo>();
		int count = data.SelfPassData.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssChallengeInfo abyssChallengeInfo = new AbyssChallengeInfo();
			abyssChallengeInfo.Phrase(data.SelfPassData[i]);
			list.Add(abyssChallengeInfo);
			if (abyssChallengeInfo.GetIsSingle())
			{
				GetOrAddSinglePassData(abyssChallengeInfo.GetChallengeId()).Add(abyssChallengeInfo);
				SetSelfSinglePassData(abyssChallengeInfo, abyssChallengeInfo.GetChallengeId());
			}
			else
			{
				GetOrAddMultiPassData(abyssChallengeInfo.GetChallengeId()).Add(abyssChallengeInfo);
				SetSelfMultiPassData(abyssChallengeInfo, abyssChallengeInfo.GetChallengeId());
			}
		}
		SelfRankInfo = list.ToArray();
		AbyssChallengeInfo[] selfRankInfo = SelfRankInfo;
		foreach (AbyssChallengeInfo obj in selfRankInfo)
		{
			int challengeId = obj.GetChallengeId();
			bool showName = obj.GetShowName();
			ChallengeAnonymousMap[challengeId] = showName;
		}
	}

	public bool GetAnonymousNameMode(int challengeId)
	{
		if (ChallengeAnonymousMap.TryGetValue(challengeId, out var value))
		{
			return value;
		}
		return true;
	}

	private void RemoveAllSelfPassData(Dictionary<int, List<AbyssChallengeInfo>> dataMap)
	{
		foreach (KeyValuePair<int, List<AbyssChallengeInfo>> item in dataMap)
		{
			List<AbyssChallengeInfo> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value[num].IsSelf)
				{
					value.RemoveAt(num);
					break;
				}
			}
		}
	}

	public void OnChallengeRankInfoUpdate(AbyssRankListResponse data)
	{
		AllSinglePassDataMap.Clear();
		AllMultiPassDataMap.Clear();
		FriendRankList = Array.Empty<AbyssChallengeInfo>();
		List<AbyssChallengeInfo> list = new List<AbyssChallengeInfo>();
		int count = data.FriendPassData.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssChallengeInfo abyssChallengeInfo = new AbyssChallengeInfo();
			abyssChallengeInfo.Phrase(data.FriendPassData[i]);
			list.Add(abyssChallengeInfo);
			if (abyssChallengeInfo.GetIsSingle())
			{
				GetOrAddSinglePassData(abyssChallengeInfo.GetChallengeId()).Add(abyssChallengeInfo);
			}
			else
			{
				GetOrAddMultiPassData(abyssChallengeInfo.GetChallengeId()).Add(abyssChallengeInfo);
			}
		}
		FriendRankList = list.ToArray();
		SelfRankInfo = Array.Empty<AbyssChallengeInfo>();
		List<AbyssChallengeInfo> list2 = new List<AbyssChallengeInfo>();
		int count2 = data.SelfPassData.Count;
		for (int j = 0; j < count2; j++)
		{
			AbyssChallengeInfo abyssChallengeInfo2 = new AbyssChallengeInfo();
			abyssChallengeInfo2.Phrase(data.SelfPassData[j]);
			list2.Add(abyssChallengeInfo2);
			if (abyssChallengeInfo2.GetIsSingle())
			{
				GetOrAddSinglePassData(abyssChallengeInfo2.GetChallengeId()).Add(abyssChallengeInfo2);
				SetSelfSinglePassData(abyssChallengeInfo2, abyssChallengeInfo2.GetChallengeId());
			}
			else
			{
				GetOrAddMultiPassData(abyssChallengeInfo2.GetChallengeId()).Add(abyssChallengeInfo2);
				SetSelfMultiPassData(abyssChallengeInfo2, abyssChallengeInfo2.GetChallengeId());
			}
		}
		SelfRankInfo = list2.ToArray();
	}

	public void RefreshAllPassDataRank(int challengeId)
	{
		List<AbyssChallengeInfo> orAddSinglePassData = GetOrAddSinglePassData(challengeId);
		RefreshPassDataRank(challengeId, orAddSinglePassData, SinglePassDataList);
		List<AbyssChallengeInfo> orAddMultiPassData = GetOrAddMultiPassData(challengeId);
		RefreshPassDataRank(challengeId, orAddMultiPassData, MultiPassDataList);
		RefreshOwnPassData(challengeId);
		RefreshSelfRankItemDataName(challengeId);
	}

	private void RefreshOwnPassData(int challengeId)
	{
		if (!AllOwnSinglePassDataMap.TryGetValue(challengeId, out AbyssChallengeInfo value))
		{
			value = CreateOwnSinglePassData(challengeId);
		}
		OwnSinglePassData = value;
		OwnSinglePassData.IsInRank = SinglePassDataList.Contains(value);
		if (!AllOwnMultiPassData.TryGetValue(challengeId, out AbyssChallengeInfo value2))
		{
			value2 = CreateOwnMultiPassData(challengeId);
		}
		OwnMultiPassData = value2;
		OwnMultiPassData.IsInRank = MultiPassDataList.Contains(value2);
	}

	private AbyssChallengeInfo CreateOwnSinglePassData(int challengeId)
	{
		AbyssChallengeInfo abyssChallengeInfo = new AbyssChallengeInfo();
		SetSelfSinglePassData(abyssChallengeInfo, challengeId);
		return abyssChallengeInfo;
	}

	private AbyssChallengeInfo CreateOwnMultiPassData(int challengeId)
	{
		AbyssChallengeInfo abyssChallengeInfo = new AbyssChallengeInfo();
		SetSelfMultiPassData(abyssChallengeInfo, challengeId);
		return abyssChallengeInfo;
	}

	private int SortNormalPassData(AbyssChallengeInfo aData, AbyssChallengeInfo bData)
	{
		if (aData.GetProgress() == bData.GetProgress())
		{
			return aData.GetPassTime() - bData.GetPassTime();
		}
		return bData.GetProgress() - aData.GetProgress();
	}

	private void RefreshPassDataRank(int challengeId, List<AbyssChallengeInfo> allDataList, List<AbyssChallengeInfo> refDataList)
	{
		refDataList.Clear();
		allDataList.Sort(SortNormalPassData);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < allDataList.Count; i++)
		{
			AbyssChallengeInfo abyssChallengeInfo = allDataList[i];
			if (i == 0)
			{
				num++;
				num2 = abyssChallengeInfo.GetPassTime();
				num3 = abyssChallengeInfo.GetProgress();
			}
			else
			{
				bool flag = abyssChallengeInfo.GetPassTime() != num2;
				bool flag2 = abyssChallengeInfo.GetProgress() != num3;
				if (flag | flag2)
				{
					num++;
					num2 = abyssChallengeInfo.GetPassTime();
					num3 = abyssChallengeInfo.GetProgress();
				}
			}
			abyssChallengeInfo.Rank = num;
			refDataList.Add(abyssChallengeInfo);
		}
	}

	public void RefreshSelfRankItemDataName(int challengeId)
	{
		if (AllSinglePassDataMap.TryGetValue(challengeId, out List<AbyssChallengeInfo> value))
		{
			foreach (AbyssChallengeInfo item in value)
			{
				if (item.IsSelfInData)
				{
					bool anonymousNameMode = GetAnonymousNameMode(challengeId);
					item.RefreshPlayerName(anonymousNameMode);
				}
			}
		}
		if (!AllMultiPassDataMap.TryGetValue(challengeId, out List<AbyssChallengeInfo> value2))
		{
			return;
		}
		foreach (AbyssChallengeInfo item2 in value2)
		{
			if (item2.IsSelfInData)
			{
				bool anonymousNameMode2 = GetAnonymousNameMode(challengeId);
				item2.RefreshPlayerName(anonymousNameMode2);
			}
		}
	}

	public AbyssChallengeInfo[] GetRankDataListByOnlineType(bool onlineState)
	{
		if (!onlineState)
		{
			return SinglePassDataList.ToArray();
		}
		return MultiPassDataList.ToArray();
	}

	public AbyssChallengeInfo GetSelfRankDataByTabType(bool onlineState)
	{
		if (!onlineState)
		{
			return OwnSinglePassData;
		}
		return OwnMultiPassData;
	}

	private List<AbyssChallengeInfo> GetOrAddSinglePassData(int challengeId)
	{
		if (!AllSinglePassDataMap.TryGetValue(challengeId, out List<AbyssChallengeInfo> value))
		{
			value = new List<AbyssChallengeInfo>();
			AllSinglePassDataMap[challengeId] = value;
		}
		return value;
	}

	private void SetSelfSinglePassData(AbyssChallengeInfo itemData, int challengeId)
	{
		itemData.IsSelf = true;
		AllOwnSinglePassDataMap[challengeId] = itemData;
	}

	private List<AbyssChallengeInfo> GetOrAddMultiPassData(int challengeId)
	{
		if (!AllMultiPassDataMap.TryGetValue(challengeId, out List<AbyssChallengeInfo> value))
		{
			value = new List<AbyssChallengeInfo>();
			AllMultiPassDataMap[challengeId] = value;
		}
		return value;
	}

	private void SetSelfMultiPassData(AbyssChallengeInfo itemData, int challengeId)
	{
		itemData.IsSelf = true;
		AllOwnMultiPassData[challengeId] = itemData;
	}

	public bool IsOwnSingleBestScore(int challengeId)
	{
		bool isEmpty = OwnSinglePassData.IsEmpty;
		bool isEmpty2 = OwnMultiPassData.IsEmpty;
		if ((isEmpty == isEmpty2) & isEmpty)
		{
			return true;
		}
		if (isEmpty != isEmpty2)
		{
			return isEmpty2;
		}
		int passTime = OwnSinglePassData.GetPassTime();
		int passTime2 = OwnMultiPassData.GetPassTime();
		return passTime <= passTime2;
	}
}
