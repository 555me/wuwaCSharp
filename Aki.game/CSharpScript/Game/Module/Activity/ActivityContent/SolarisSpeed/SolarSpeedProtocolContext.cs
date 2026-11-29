using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedProtocolContext : ActivityBaseData
{
	private readonly SolarSpeedModel AttachedModel;

	private readonly Dictionary<int, TeamParkourLevelPlayInfo> LevelMsgCache = new Dictionary<int, TeamParkourLevelPlayInfo>();

	private readonly Dictionary<int, ActivityTask> TaskMsgCache = new Dictionary<int, ActivityTask>();

	public int CurrentRankPointsCache;

	public int CurrentDistancePointsCache;

	public readonly Dictionary<int, PlayerSettleInfo> PlayerSettleMsgCache = new Dictionary<int, PlayerSettleInfo>();

	public SolarSpeedProtocolContext(SolarSpeedModel model)
	{
		AttachedModel = model;
	}

	public void Dispose()
	{
		LevelMsgCache.Clear();
		TaskMsgCache.Clear();
	}

	protected override void PhraseEx(ActivityData data)
	{
		TeamParkourLevelActivityInfo teamParkourLevelActivityInfo = data.TeamParkourLevelActivityInfo;
		if (teamParkourLevelActivityInfo != null)
		{
			ParseActivityInfo(teamParkourLevelActivityInfo);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!AttachedModel.HasRewardRedDot)
		{
			return AttachedModel.HasLevelRedDot;
		}
		return true;
	}

	private void ParseActivityInfo(TeamParkourLevelActivityInfo data)
	{
		LevelMsgCache.Clear();
		TaskMsgCache.Clear();
		foreach (TeamParkourLevelPlayInfo teamParkourLevelPlayInfo in data.TeamParkourLevelPlayInfos)
		{
			LevelMsgCache[teamParkourLevelPlayInfo.LevelId] = teamParkourLevelPlayInfo;
		}
		if (data.ActivityTaskDatas == null)
		{
			return;
		}
		foreach (ActivityTask activityTask in data.ActivityTaskDatas.ActivityTasks)
		{
			TaskMsgCache[activityTask.Id] = activityTask;
		}
	}

	public void ParseTeamParkourTaskNotify(TeamParkourTaskNotify msg)
	{
		ActivityTask activityTask = msg.ActivityTask;
		if (activityTask != null)
		{
			TaskMsgCache[activityTask.Id] = activityTask;
		}
	}

	public void ParseTeamParkourSettleNotify(TeamParkourSettleNotify msg)
	{
		ResetTeamParkourSettleCache();
		int? id = PlayerInfoModel.Instance.GetId();
		foreach (PlayerSettleInfo playerSettleInfo in msg.PlayerSettleInfos)
		{
			PlayerSettleMsgCache[playerSettleInfo.PlayerId] = playerSettleInfo;
			if (id != playerSettleInfo.PlayerId)
			{
				continue;
			}
			CurrentRankPointsCache = playerSettleInfo.RankPoints;
			CurrentDistancePointsCache = playerSettleInfo.DistancePoints;
			if (LevelMsgCache.TryGetValue(msg.LevelId, out TeamParkourLevelPlayInfo value))
			{
				if (value.Ranking == 0 || playerSettleInfo.Ranking < value.Ranking)
				{
					value.Ranking = playerSettleInfo.Ranking;
				}
				int num = playerSettleInfo.RankPoints + playerSettleInfo.DistancePoints;
				if (num > value.Score)
				{
					value.Score = num;
				}
				if (value.TimeCost == 0)
				{
					value.TimeCost = playerSettleInfo.ConsumeTime;
				}
				else if (playerSettleInfo.ConsumeTime != 0 && playerSettleInfo.ConsumeTime < value.TimeCost)
				{
					value.TimeCost = playerSettleInfo.ConsumeTime;
				}
			}
		}
	}

	public void ResetTeamParkourSettleCache()
	{
		CurrentRankPointsCache = 0;
		CurrentDistancePointsCache = 0;
		PlayerSettleMsgCache.Clear();
	}

	public int GetScoreById(int id)
	{
		if (!LevelMsgCache.TryGetValue(id, out TeamParkourLevelPlayInfo value))
		{
			return 0;
		}
		return value.Score;
	}

	public int GetRankingById(int id)
	{
		if (!LevelMsgCache.TryGetValue(id, out TeamParkourLevelPlayInfo value))
		{
			return 0;
		}
		return value.Ranking;
	}

	public int GetStartTime(int id)
	{
		if (!LevelMsgCache.TryGetValue(id, out TeamParkourLevelPlayInfo value))
		{
			return 0;
		}
		return value.StartTime;
	}

	public int GetLapRecord(int id)
	{
		if (!LevelMsgCache.TryGetValue(id, out TeamParkourLevelPlayInfo value))
		{
			return 0;
		}
		return value.TimeCost;
	}

	public int GetCurrentProgressById(int id)
	{
		if (!TaskMsgCache.TryGetValue(id, out ActivityTask value))
		{
			return 0;
		}
		return value.Current;
	}

	public int GetCurrentProgressTargetById(int id)
	{
		if (!TaskMsgCache.TryGetValue(id, out ActivityTask value))
		{
			return 0;
		}
		return value.Target;
	}

	public Nullable GetTaskStateById(int id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!TaskMsgCache.TryGetValue(id, out ActivityTask value))
		{
			return null;
		}
		return value.Status;
	}

	public void SetTaskStateRewardedById(int id)
	{
		if (TaskMsgCache.TryGetValue(id, out ActivityTask value))
		{
			value.Status = (ActivityTaskState)2;
		}
	}
}
