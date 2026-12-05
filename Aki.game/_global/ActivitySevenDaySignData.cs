using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivitySevenDaySignData : ActivityBaseData
{
	private List<SignState>? DayRewardStateList;

	private bool RewardFreeIsGet;

	protected override void PhraseEx(ActivityData data)
	{
		DayRewardStateList = new List<SignState>((IEnumerable<SignState>)data.SignActivity.SignStateList);
		RewardFreeIsGet = data.SignActivity.RewardFree;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ActivityId", Id);
		buffer[1] = ("SignStateList", DayRewardStateList);
		instance.Info((ELogModule)199, (ELogAuthor)38, "[ActivitySevenDaySign][Phrase]签到活动签到状态打印", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsAllSignRewardReceived();
	}

	public bool IsAllSignRewardReceived()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (DayRewardStateList == null)
		{
			return false;
		}
		foreach (SignState dayRewardState in DayRewardStateList)
		{
			if ((int)dayRewardState != 2)
			{
				return false;
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		foreach (SignState dayRewardState in DayRewardStateList)
		{
			if ((int)dayRewardState == 1)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateActivityData(SignActivitySignStateNotify notify)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		DayRewardStateList[notify.Index] = notify.SignState;
		CheckGrandRewardRefresh(notify.Index);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActivityId", Id);
		buffer[1] = ("SignIndex", notify.Index);
		buffer[2] = ("SignState", notify.SignState);
		buffer[3] = ("SignStateList", DayRewardStateList);
		instance.Info((ELogModule)199, (ELogAuthor)38, "[ActivitySevenDaySign][UpdateData]签到活动签到状态改变", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void CheckGrandRewardRefresh(int day)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(Id);
		if (!activitySignById.HasValue)
		{
			return;
		}
		ActivitySign value = activitySignById.Value;
		if (value.GrandRewardIdLength <= 0)
		{
			return;
		}
		int num = -1;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			value = activitySignById.Value;
			if (num3 >= value.GrandRewardIdLength)
			{
				break;
			}
			ActivitySignGrandRewardConfig instance = ActivitySignGrandRewardConfig.Instance;
			value = activitySignById.Value;
			Nullable byId = instance.GetById(value.GrandRewardId(num2));
			if (byId.HasValue)
			{
				ActivitySignGrandReward value2 = byId.Value;
				if (value2.GrandRewardIndex - 1 == day)
				{
					num = num2;
					break;
				}
			}
			num2++;
		}
		if (num != -1)
		{
			EventSystem.Instance.Emit(EEventName.ActivitySignGrandRewardRefresh);
		}
	}

	public void SetRewardToGotState(int day)
	{
		DayRewardStateList[day] = (SignState)2;
	}

	public OneItemConfig[]? GetRewardByDay(int day)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityRewardByDay = ActivitySevenDaySignConfig.Instance.GetActivityRewardByDay(Id, day);
		if (!activityRewardByDay.HasValue)
		{
			return null;
		}
		return new OneItemConfig[1] { activityRewardByDay.Value };
	}

	public string? GetBigRewardIcon(int actId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(actId);
		if (!activitySignById.HasValue)
		{
			return null;
		}
		ActivitySign valueOrDefault = activitySignById.GetValueOrDefault();
		return valueOrDefault.ImportantRewardIcon;
	}

	public Nullable GetRewardStateByDay(int day)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return DayRewardStateList[day];
	}

	public int GetImportantItemIndex()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(Id);
		if (activitySignById.HasValue)
		{
			ActivitySign value = activitySignById.Value;
			return value.ImportantRewardIndex;
		}
		return 0;
	}

	public int GetImportantRewardType()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(Id);
		if (!activitySignById.HasValue)
		{
			return 0;
		}
		ActivitySign value = activitySignById.Value;
		return value.ImportantRewardType;
	}

	public void SetFreeRewardIsGet(bool value)
	{
		RewardFreeIsGet = value;
	}

	public bool GetFreeRewardIsGet()
	{
		return RewardFreeIsGet;
	}
}
