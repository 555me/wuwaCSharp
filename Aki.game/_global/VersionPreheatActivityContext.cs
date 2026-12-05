using System.Collections.Generic;
using Aki.Protocol;

public class VersionPreheatActivityContext : ActivityBaseData
{
	private readonly Dictionary<int, PreheatSignSurveyInfo> SurveyInfoCache = new Dictionary<int, PreheatSignSurveyInfo>();

	private readonly Dictionary<int, VersionPreheatQuestInfoCache> QuestCacheInternal = new Dictionary<int, VersionPreheatQuestInfoCache>();

	public Dictionary<int, VersionPreheatQuestInfoCache> QuestCache => QuestCacheInternal;

	protected override void PhraseEx(ActivityData data)
	{
		PreheatSignActivityInfo preheatSignActivityInfo = data.PreheatSignActivityInfo;
		if (preheatSignActivityInfo == null)
		{
			return;
		}
		QuestCacheInternal.Clear();
		foreach (PreheatSignNodeInfo preheatSignNodeInfo in preheatSignActivityInfo.PreheatSignNodeInfos)
		{
			VersionPreheatQuestInfoCache value = new VersionPreheatQuestInfoCache
			{
				Meta = preheatSignNodeInfo,
				Id = preheatSignNodeInfo.PreheatNodeId,
				UnlockTimestamp = preheatSignNodeInfo.UnlockTime,
				Rewarded = preheatSignNodeInfo.Rewarded
			};
			QuestCacheInternal[preheatSignNodeInfo.PreheatNodeId] = value;
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return VersionPreheatModel.Instance.HasNewQuest;
	}

	public void Dispose()
	{
	}

	public void SyncPreheatSignSurveyInfo(int id, PreheatSignSurveyInfo info)
	{
		SurveyInfoCache[id] = info;
	}

	public void SyncPreheatRewardedState(int id)
	{
		if (QuestCacheInternal.TryGetValue(id, out VersionPreheatQuestInfoCache value))
		{
			value.Rewarded = true;
		}
	}

	public long GetVoteLeftCountById(int id)
	{
		if (SurveyInfoCache.TryGetValue(id, out PreheatSignSurveyInfo value))
		{
			return value.SupportNum;
		}
		return 0L;
	}

	public long GetVoteRightCountById(int id)
	{
		if (SurveyInfoCache.TryGetValue(id, out PreheatSignSurveyInfo value))
		{
			return value.OpposeNum;
		}
		return 0L;
	}

	public bool IsRewardedById(int id)
	{
		if (QuestCacheInternal.TryGetValue(id, out VersionPreheatQuestInfoCache value))
		{
			return value.Rewarded;
		}
		return false;
	}

	public bool? IsLeftChosen(int id)
	{
		if (SurveyInfoCache.TryGetValue(id, out PreheatSignSurveyInfo value))
		{
			return value.AnswerStatus;
		}
		return null;
	}
}
