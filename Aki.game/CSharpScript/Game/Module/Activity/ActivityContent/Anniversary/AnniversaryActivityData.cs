using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversaryActivityData : ActivityBaseData
{
	private readonly Dictionary<EAnniversarySubId, AnniversarySubActivityDataBase> SubActivityDataMap = new Dictionary<EAnniversarySubId, AnniversarySubActivityDataBase>();

	private List<int> PersonalRewardIds = new List<int>();

	private List<int> WorldRewardIds = new List<int>();

	private readonly HashSet<int> RelativeActivityIds = new HashSet<int>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		if (data != null && data.ThemeCelebration != null)
		{
			PersonalRewardIds = new List<int>();
			foreach (int personalRewardId in data.ThemeCelebration.PersonalRewardIds)
			{
				PersonalRewardIds.Add(personalRewardId);
			}
			WorldRewardIds = new List<int>();
			foreach (int worldRewardId in data.ThemeCelebration.WorldRewardIds)
			{
				WorldRewardIds.Add(worldRewardId);
			}
		}
		InitSubActivityData();
		object obj;
		if (data == null)
		{
			obj = null;
		}
		else
		{
			ThemeCelebration themeCelebration = data.ThemeCelebration;
			obj = ((themeCelebration != null) ? themeCelebration.SubActivityTimes : null);
		}
		RepeatedField<SubActivityBeginTime> val = (RepeatedField<SubActivityBeginTime>)obj;
		List<SubActivityBeginTime> list = new List<SubActivityBeginTime>();
		if (val != null)
		{
			foreach (SubActivityBeginTime item in val)
			{
				list.Add(item);
			}
		}
		InitSubActivityUnlockTimeMap(list);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}), 20f, (Stat)null, (string)null, true, 1f);
	}

	private void InitSubActivityUnlockTimeMap(IReadOnlyList<SubActivityBeginTime> times)
	{
		if (times == null || times.Count == 0)
		{
			return;
		}
		foreach (SubActivityBeginTime time in times)
		{
			EAnniversarySubId id = (EAnniversarySubId)time.Id;
			AnniversarySubActivityDataBase targetSubActivityData = GetTargetSubActivityData(id);
			if (targetSubActivityData != null)
			{
				long unlockTime = MathUtils.Instance.LongToBigInt(time.BeginTime);
				targetSubActivityData.SetUnlockTime(unlockTime);
			}
		}
	}

	private void InitSubActivityData()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SubActivityDataMap.Clear();
		IReadOnlyList<AnniversaryEntrance> anniversaryEntranceAll = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceAll();
		if (anniversaryEntranceAll == null)
		{
			return;
		}
		foreach (AnniversaryEntrance item in anniversaryEntranceAll)
		{
			AnniversaryEntrance current = item;
			EAnniversarySubId id = (EAnniversarySubId)current.Id;
			AnniversarySubActivityDataBase anniversarySubActivityDataBase = null;
			switch (id)
			{
			case EAnniversarySubId.Pinball:
				anniversarySubActivityDataBase = new AnniversarySubActivityPinball((int)id);
				break;
			case EAnniversarySubId.DangoRun:
				anniversarySubActivityDataBase = new AnniversarySubActivityDangoRun((int)id);
				break;
			case EAnniversarySubId.AnniversaryGift:
				anniversarySubActivityDataBase = new AnniversarySubActivityAnniversaryGift((int)id);
				break;
			case EAnniversarySubId.WuWuPack:
				anniversarySubActivityDataBase = new AnniversarySubActivityWuWuPack((int)id);
				break;
			}
			if (anniversarySubActivityDataBase != null)
			{
				SubActivityDataMap[id] = anniversarySubActivityDataBase;
			}
		}
		RebuildRelativeActivityIds();
	}

	public AnniversarySubActivityDataBase? GetTargetSubActivityData(EAnniversarySubId id)
	{
		if (SubActivityDataMap.TryGetValue(id, out AnniversarySubActivityDataBase value))
		{
			return value;
		}
		return null;
	}

	private void RebuildRelativeActivityIds()
	{
		RelativeActivityIds.Clear();
		foreach (AnniversarySubActivityDataBase value in SubActivityDataMap.Values)
		{
			int activityId = value.GetActivityId();
			if (activityId > 0)
			{
				RelativeActivityIds.Add(activityId);
			}
		}
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("AnniversaryRedDotRelativeActivityList");
		if (intArrayConfig == null)
		{
			return;
		}
		foreach (int item in intArrayConfig)
		{
			if (item > 0)
			{
				RelativeActivityIds.Add(item);
			}
		}
	}

	public bool IsRelativeActivityId(int activityId)
	{
		return RelativeActivityIds.Contains(activityId);
	}

	public void UpdatePersonalRewardIds(List<int> rewardIds)
	{
		foreach (int rewardId in rewardIds)
		{
			if (!PersonalRewardIds.Contains(rewardId))
			{
				PersonalRewardIds.Add(rewardId);
			}
		}
	}

	public void UpdateWorldRewardIds(List<int> rewardIds)
	{
		foreach (int rewardId in rewardIds)
		{
			if (!WorldRewardIds.Contains(rewardId))
			{
				WorldRewardIds.Add(rewardId);
			}
		}
	}

	public List<int> GetWorldRewardIds()
	{
		return WorldRewardIds;
	}

	public List<int> GetPersonalRewardIds()
	{
		return PersonalRewardIds;
	}

	public int GetPersonalCurProgress()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(74);
	}

	public bool NeedPlayWorldProgressNumberTweenToday()
	{
		int num = (int)(TimeUtil.Instance.GetCurrentCrossDayStamp() / (double)TimeUtil.Instance.InverseMillisecond);
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 10, 0, 0) != num;
	}

	public void MarkWorldProgressNumberTweenPlayedToday()
	{
		int value = (int)(TimeUtil.Instance.GetCurrentCrossDayStamp() / (double)TimeUtil.Instance.InverseMillisecond);
		ActivityModel.Instance.SaveActivityData(Id, 10, 0, 0, value);
	}

	public int GetWorldCurProgressIdForActivityDay(int realValidDay)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WorldProgressCurve> worldProgressCurveAll = AnniversaryActivityConfig.Instance.GetWorldProgressCurveAll();
		if (worldProgressCurveAll == null || worldProgressCurveAll.Count == 0)
		{
			return 0;
		}
		int personalCurProgress = GetPersonalCurProgress();
		int result = 0;
		for (int num = worldProgressCurveAll.Count - 1; num >= 0; num--)
		{
			WorldProgressCurve val = worldProgressCurveAll[num];
			if (val.OpenDay <= realValidDay && personalCurProgress >= val.PersonalScore)
			{
				result = val.Id;
				break;
			}
		}
		return result;
	}

	public int GetWorldCurProgressId()
	{
		long beginOpenTime = BeginOpenTime;
		if (beginOpenTime <= 0)
		{
			return 0;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime <= (double)beginOpenTime)
		{
			return 0;
		}
		int realValidDay = (int)Math.Floor((serverTime - (double)beginOpenTime) / (double)TimeUtil.Instance.OneDaySeconds);
		return GetWorldCurProgressIdForActivityDay(realValidDay);
	}

	public bool IsPreviousProgressFull()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		long beginOpenTime = BeginOpenTime;
		if (beginOpenTime <= 0)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime <= (double)beginOpenTime)
		{
			return false;
		}
		IReadOnlyList<WorldProgressCurve> worldProgressCurveAll = AnniversaryActivityConfig.Instance.GetWorldProgressCurveAll();
		if (worldProgressCurveAll == null || worldProgressCurveAll.Count == 0)
		{
			return false;
		}
		int num = 0;
		foreach (WorldProgressCurve item in worldProgressCurveAll)
		{
			WorldProgressCurve current = item;
			if (current.Percent > num)
			{
				num = current.Percent;
			}
		}
		int num2 = (int)Math.Floor((serverTime - (double)beginOpenTime) / (double)TimeUtil.Instance.OneDaySeconds) - 1;
		if (num2 < 0)
		{
			return false;
		}
		int worldCurProgressIdForActivityDay = GetWorldCurProgressIdForActivityDay(num2);
		Nullable worldProgressCurveById = AnniversaryActivityConfig.Instance.GetWorldProgressCurveById(worldCurProgressIdForActivityDay);
		int num3;
		if (!worldProgressCurveById.HasValue)
		{
			num3 = 0;
		}
		else
		{
			WorldProgressCurve value = worldProgressCurveById.Value;
			num3 = value.Percent;
		}
		return num3 >= num;
	}

	public bool IsCurrentProgressFull()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WorldProgressCurve> worldProgressCurveAll = AnniversaryActivityConfig.Instance.GetWorldProgressCurveAll();
		if (worldProgressCurveAll == null || worldProgressCurveAll.Count == 0)
		{
			return false;
		}
		int num = 0;
		foreach (WorldProgressCurve item in worldProgressCurveAll)
		{
			WorldProgressCurve current = item;
			if (current.Percent > num)
			{
				num = current.Percent;
			}
		}
		int worldCurProgressId = GetWorldCurProgressId();
		Nullable worldProgressCurveById = AnniversaryActivityConfig.Instance.GetWorldProgressCurveById(worldCurProgressId);
		int num2;
		if (!worldProgressCurveById.HasValue)
		{
			num2 = 0;
		}
		else
		{
			WorldProgressCurve value = worldProgressCurveById.Value;
			num2 = value.Percent;
		}
		return num2 >= num;
	}

	public List<int>? GetWorldCanReceiveRewardIds()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WorldProgressCurve> worldProgressCurveHadReward = AnniversaryActivityConfig.Instance.GetWorldProgressCurveHadReward();
		List<int> list = new List<int>();
		int worldCurProgressId = GetWorldCurProgressId();
		if (worldProgressCurveHadReward != null)
		{
			foreach (WorldProgressCurve item in worldProgressCurveHadReward)
			{
				WorldProgressCurve current = item;
				if (worldCurProgressId >= current.Id && !WorldRewardIds.Contains(current.Id))
				{
					list.Add(current.Id);
				}
			}
		}
		return list;
	}

	public List<int>? GetPersonalCanReceiveRewardIds()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PersonProgressCurve> personProgressCurveAll = AnniversaryActivityConfig.Instance.GetPersonProgressCurveAll();
		List<int> list = new List<int>();
		if (personProgressCurveAll != null)
		{
			foreach (PersonProgressCurve item in personProgressCurveAll)
			{
				PersonProgressCurve current = item;
				if (TargetPersonalCanReceive(current.Id))
				{
					list.Add(current.Id);
				}
			}
		}
		return list;
	}

	public bool TargetPersonalCanReceive(int cfgId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable personProgressCurveById = AnniversaryActivityConfig.Instance.GetPersonProgressCurveById(cfgId);
		if (!personProgressCurveById.HasValue)
		{
			return false;
		}
		int personalCurProgress = GetPersonalCurProgress();
		PersonProgressCurve value = personProgressCurveById.Value;
		if (value.DropId > 0)
		{
			value = personProgressCurveById.Value;
			if (personalCurProgress >= value.Progress)
			{
				List<int> personalRewardIds = PersonalRewardIds;
				value = personProgressCurveById.Value;
				if (!personalRewardIds.Contains(value.Id))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WorldProgressCurve> worldProgressCurveHadReward = AnniversaryActivityConfig.Instance.GetWorldProgressCurveHadReward();
		int worldCurProgressId = GetWorldCurProgressId();
		if (worldProgressCurveHadReward != null)
		{
			foreach (WorldProgressCurve item in worldProgressCurveHadReward)
			{
				WorldProgressCurve current = item;
				if (worldCurProgressId >= current.Id && !WorldRewardIds.Contains(current.Id))
				{
					return true;
				}
			}
		}
		IReadOnlyList<PersonProgressCurve> personProgressCurveAll = AnniversaryActivityConfig.Instance.GetPersonProgressCurveAll();
		if (personProgressCurveAll != null)
		{
			foreach (PersonProgressCurve item2 in personProgressCurveAll)
			{
				PersonProgressCurve current2 = item2;
				if (TargetPersonalCanReceive(current2.Id))
				{
					return true;
				}
			}
		}
		foreach (int relativeActivityId in RelativeActivityIds)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(relativeActivityId);
			if (activityById != null && activityById.RedPointShowState)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (SubActivityDataMap.Count == 0)
		{
			return false;
		}
		using (Dictionary<EAnniversarySubId, AnniversarySubActivityDataBase>.ValueCollection.Enumerator enumerator = SubActivityDataMap.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ActivityBaseData activityData = enumerator.Current.GetActivityData();
				if (activityData != null && !activityData.FinishSinkState)
				{
					return false;
				}
				return true;
			}
		}
		return true;
	}
}
