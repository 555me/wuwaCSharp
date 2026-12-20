using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskProtocolContext : ActivityBaseData, IMowingRiskContextDisposable
{
	private readonly Dictionary<int, RiskHarvestInstInfo> InstanceInfoCache = new Dictionary<int, RiskHarvestInstInfo>();

	private RiskHarvestInstArtifactInfo? ArtifactInfoCache;

	private readonly Dictionary<int, int> BasicBuffInfoInBattleCache = new Dictionary<int, int>();

	private readonly MowingRiskInBattleRecordData InBattleRecordData = new MowingRiskInBattleRecordData();

	private readonly HashSet<int> RewardedScoreCache = new HashSet<int>();

	private readonly HashSet<int> UnlockBuffCache = new HashSet<int>();

	private int TotalScoreCache;

	public Dictionary<int, RiskHarvestInstInfo> InstanceInfo => InstanceInfoCache;

	public RiskHarvestInstArtifactInfo? ArtifactInfo
	{
		get
		{
			if (ArtifactInfoCache == null)
			{
				Log.Instance.Error((ELogModule)237, (ELogAuthor)65, "尚未获得割草局内buff数据", default(ReadOnlySpan<(string, object)>));
			}
			return ArtifactInfoCache;
		}
	}

	public int ArtifactId
	{
		get
		{
			RiskHarvestInstArtifactInfo? artifactInfoCache = ArtifactInfoCache;
			if (artifactInfoCache == null)
			{
				return 0;
			}
			return artifactInfoCache.Id;
		}
	}

	public int ArtifactBasicBuffTotalCount
	{
		get
		{
			RiskHarvestInstArtifactInfo? artifactInfoCache = ArtifactInfoCache;
			if (artifactInfoCache == null)
			{
				return 0;
			}
			return artifactInfoCache.Progress;
		}
	}

	public Dictionary<int, int> BasicBuffInfoInBattle => BasicBuffInfoInBattleCache;

	public int TotalScore => TotalScoreCache;

	public int UnlockBuffTotalCount => UnlockBuffCache.Count;

	public HashSet<int> UnlockBuff => UnlockBuffCache;

	protected override void OnInit(ActivityData data)
	{
		MowingRiskModel.Instance.InitContext();
	}

	public void Dispose()
	{
	}

	protected override void PhraseEx(ActivityData data)
	{
		RiskHarvestActivityInfo riskHarvestActivityInfo = data.RiskHarvestActivityInfo;
		if (riskHarvestActivityInfo != null)
		{
			ParseActivityInfo(riskHarvestActivityInfo);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		MowingRiskModel instance = MowingRiskModel.Instance;
		if (!instance.HasAnyReward)
		{
			return instance.IsNewInstanceOpen;
		}
		return true;
	}

	public void ParseRiskHarvestEndNotify(RiskHarvestEndNotify msg)
	{
	}

	public void ParseRiskHarvestInstUpdateNotify(RiskHarvestInstUpdateNotify msg)
	{
		ParseInstInfosIncremental((IReadOnlyList<RiskHarvestInstInfo>)msg.InstInfos);
	}

	public void ParseRiskHarvestArtifactNotify(RiskHarvestArtifactNotify msg)
	{
		ParseArtifactInfo(msg.ArtifactInfo);
	}

	public void ParseRiskHarvestBuffUpdateNotify(RiskHarvestBuffUpdateNotify msg)
	{
		ParseArtifactInfo(msg.ArtifactInfo);
	}

	public void ParseRiskHarvestBuffUnlockNotify(RiskHarvestBuffUnlockNotify msg)
	{
		ParseUnlockBuffGroup((IReadOnlyList<int>)msg.UnlockBuffGroup);
	}

	public void ParseRiskHarvestActivityUpdateNotify(RiskHarvestActivityUpdateNotify msg)
	{
		RiskHarvestActivityInfo activityInfo = msg.ActivityInfo;
		if (activityInfo != null)
		{
			ParseActivityInfo(activityInfo);
		}
	}

	private void ParseInstInfosIncremental(IReadOnlyList<RiskHarvestInstInfo> data)
	{
		foreach (RiskHarvestInstInfo datum in data)
		{
			if (InstanceInfoCache.TryGetValue(datum.Id, out RiskHarvestInstInfo value))
			{
				TotalScoreCache -= value.Score;
			}
			InstanceInfoCache[datum.Id] = datum;
			TotalScoreCache += datum.Score;
		}
	}

	private void ParseInstInfosAll(IReadOnlyList<RiskHarvestInstInfo> data)
	{
		TotalScoreCache = 0;
		foreach (RiskHarvestInstInfo datum in data)
		{
			InstanceInfoCache[datum.Id] = datum;
			TotalScoreCache += datum.Score;
		}
	}

	private void ParseRewardedScores(IReadOnlyList<int> data)
	{
		RewardedScoreCache.Clear();
		foreach (int datum in data)
		{
			RewardedScoreCache.Add(datum);
		}
	}

	private void ParseUnlockBuffGroup(IReadOnlyList<int> data)
	{
		foreach (int datum in data)
		{
			UnlockBuffCache.Add(datum);
		}
	}

	private void ParseArtifactInfo(RiskHarvestInstArtifactInfo? data)
	{
		if (data == null)
		{
			return;
		}
		ArtifactInfoCache = data;
		BasicBuffInfoInBattleCache.Clear();
		foreach (RiskHarvestInstBuffInfo buff in data.Buffs)
		{
			BasicBuffInfoInBattleCache[buff.Id] = buff.Count;
		}
	}

	private void ParseActivityInfo(RiskHarvestActivityInfo data)
	{
		ParseInstInfosAll((IReadOnlyList<RiskHarvestInstInfo>)data.InstInfos);
		ParseRewardedScores((IReadOnlyList<int>)data.RewardedScores);
		ParseUnlockBuffGroup((IReadOnlyList<int>)data.UnlockBuffGroups);
	}

	public bool IsBuffUnlocked(int id)
	{
		return UnlockBuffCache.Contains(id);
	}

	public int? GetBuffCountInBattleById(int id)
	{
		if (!BasicBuffInfoInBattleCache.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public int GetScoreById(int id)
	{
		if (!InstanceInfoCache.TryGetValue(id, out RiskHarvestInstInfo value))
		{
			return 0;
		}
		return value.Score;
	}

	public bool IsInstanceUnlockedById(int id)
	{
		if (InstanceInfoCache.TryGetValue(id, out RiskHarvestInstInfo value))
		{
			return value.IsUnlock;
		}
		return false;
	}

	public bool IsInstancePlayedById(int id)
	{
		if (InstanceInfoCache.TryGetValue(id, out RiskHarvestInstInfo value))
		{
			return value.Pass;
		}
		return false;
	}

	public double GetInstanceUnlockTimestampById(int id)
	{
		InstanceInfoCache.TryGetValue(id, out RiskHarvestInstInfo value);
		long? num = ((value != null) ? new long?(value.UnlockTime) : ((long?)null));
		if (!num.HasValue)
		{
			return double.MaxValue;
		}
		return num.Value;
	}

	public bool IsInstancePassUnlockTimeById(int id)
	{
		return TimeUtil.Instance.GetServerTimeStamp() >= GetInstanceUnlockTimestampById(id);
	}

	public void ResetCacheInBattle()
	{
		ArtifactInfoCache = null;
		BasicBuffInfoInBattleCache.Clear();
		InBattleRecordData.Clear();
	}

	public bool HasScoreRewarded(int id)
	{
		return RewardedScoreCache.Contains(id);
	}

	public void RecordBuffId(int buffId)
	{
		InBattleRecordData.BasicBuffRecord.Add(buffId);
	}

	public HashSet<int> GetRecordBuffIdSet()
	{
		return InBattleRecordData.BasicBuffRecord;
	}

	public void RecordProgressPanelBasicBuffCount(int count)
	{
		InBattleRecordData.ProgressPanelBasicBuffCountRecord = count;
	}

	public int GetProgressPanelBasicBuffCountRecord()
	{
		return InBattleRecordData.ProgressPanelBasicBuffCountRecord;
	}
}
