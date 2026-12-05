using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;

public class DropCatchGameplayViewModel
{
	private int CurGameplayId;

	private float CurScore;

	private readonly Dictionary<int, int> DropItemRecord = new Dictionary<int, int>();

	private readonly List<float> ScoreLevels = new List<float>();

	private string GameplayTimeStamp = "";

	private float SkillTimes;

	private float AddTime;

	public int GetCurGameplayId()
	{
		return CurGameplayId;
	}

	public void SetCurGameplayId(int gameplayId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		CurGameplayId = gameplayId;
		ScoreLevels.Clear();
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(gameplayId);
		if (!dropCatchGameplayById.HasValue)
		{
			return;
		}
		DropCatchGameplay value = dropCatchGameplayById.Value;
		int[] array = value.RewardIds();
		foreach (int id in array)
		{
			List<float> scoreLevels = ScoreLevels;
			Nullable dropCatchRewardById = DropCatchConfig.Instance.GetDropCatchRewardById(id);
			int num;
			if (!dropCatchRewardById.HasValue)
			{
				num = 0;
			}
			else
			{
				DropCatchReward valueOrDefault = dropCatchRewardById.GetValueOrDefault();
				num = valueOrDefault.Score;
			}
			scoreLevels.Add(num);
		}
	}

	public void AddScore(float score)
	{
		CurScore += score;
	}

	public float GetCurScore()
	{
		return CurScore;
	}

	public Dictionary<int, int> GetDropItemRecord()
	{
		return DropItemRecord;
	}

	public void AddDropItemRecord(int itemId)
	{
		DropItemRecord.TryGetValue(itemId, out var value);
		value++;
		if (DropItemRecord.ContainsKey(itemId))
		{
			DropItemRecord[itemId] = value;
		}
		else
		{
			DropItemRecord.Add(itemId, value);
		}
	}

	public List<float> GetScoreLevels()
	{
		return ScoreLevels;
	}

	public string GetGameplayTimeStamp()
	{
		return GameplayTimeStamp;
	}

	public void SetGameplayTimeStamp(string timestamp)
	{
		GameplayTimeStamp = timestamp;
	}

	public void AddSkillTimes()
	{
		SkillTimes++;
	}

	public float GetSkillTimes()
	{
		return SkillTimes;
	}

	public void AddAddTime(float time)
	{
		AddTime += time;
	}

	public float GetAddTime()
	{
		return AddTime;
	}

	public void Reset()
	{
		CurScore = 0f;
		DropItemRecord.Clear();
		GameplayTimeStamp = "";
		SkillTimes = 0f;
		AddTime = 0f;
	}
}
