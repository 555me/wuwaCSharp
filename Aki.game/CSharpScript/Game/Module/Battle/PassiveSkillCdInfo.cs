using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Battle;

public class PassiveSkillCdInfo
{
	private const int MAX_CD_COUNT = 20;

	public long SkillId;

	public float SkillCd;

	public float Threshold;

	public bool IsShareAllCdSkill;

	public readonly HashSet<int> EntityIds = new HashSet<int>();

	public float CurMaxCd;

	public readonly OrderedDictionary<int, double> SkillCdFinishStampMap = new OrderedDictionary<int, double>();

	public int MaxUseCount = 1;

	public Dictionary<int, int>? UsedCountMap;

	public double GetCurRemainingCd(int entityId)
	{
		double valueOrDefault = SkillCdFinishStampMap.GetValueOrDefault(entityId, 0.0);
		if (valueOrDefault != 0.0)
		{
			return (valueOrDefault - Time.Instance.FlowTime) * TimeUtil.Instance.Millisecond;
		}
		return 0.0;
	}

	public bool IsInCd(int entityId)
	{
		return GetCurRemainingCd(entityId) > (double)Math.Max(Threshold, 0f);
	}

	private void RemoveInvalidCd()
	{
		List<int> list = new List<int>();
		foreach (int key in SkillCdFinishStampMap.Keys)
		{
			if (IsInCd(key))
			{
				break;
			}
			list.Add(key);
		}
		foreach (int item in list)
		{
			SkillCdFinishStampMap.Remove(item);
		}
		if (SkillCdFinishStampMap.Count < 20)
		{
			return;
		}
		int? num = null;
		if (EntityIds.Count > 0)
		{
			HashSet<int>.Enumerator enumerator3 = EntityIds.GetEnumerator();
			if (enumerator3.MoveNext())
			{
				num = enumerator3.Current;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("skillId", SkillId);
		buffer[1] = ("firstEntityId", num);
		instance.Info((ELogModule)35, (ELogAuthor)86, "被动技能CD数量超上限,移除最先的entityCD", (ReadOnlySpan<(string, object)>)buffer);
		if (num.HasValue)
		{
			SkillCdFinishStampMap.Remove(num.Value);
		}
	}

	public bool StartCd(long skillId, int entityId, float cdTime = -1f)
	{
		if (IsInCd(entityId))
		{
			return false;
		}
		if (MaxUseCount > 1)
		{
			if (UsedCountMap == null)
			{
				UsedCountMap = new Dictionary<int, int>();
			}
			int num = UsedCountMap.GetValueOrDefault(entityId, 0) + 1;
			if (num < MaxUseCount)
			{
				UsedCountMap[entityId] = num;
				return false;
			}
			UsedCountMap.Remove(entityId);
		}
		float num2 = cdTime;
		if (num2 == -1f)
		{
			num2 = SkillCd;
		}
		if (num2 <= 0f)
		{
			return true;
		}
		CurMaxCd = num2;
		double valueOrDefault = SkillCdFinishStampMap.GetValueOrDefault(entityId, 0.0);
		double value = ((Time.Instance.FlowTime > valueOrDefault) ? Time.Instance.FlowTime : valueOrDefault) + (double)(num2 * (float)TimeUtil.Instance.InverseMillisecond);
		RemoveInvalidCd();
		SkillCdFinishStampMap.Remove(entityId);
		SkillCdFinishStampMap.Add(entityId, value);
		return true;
	}

	public void ResetAllCd()
	{
		SkillCdFinishStampMap.Clear();
		UsedCountMap?.Clear();
	}
}
