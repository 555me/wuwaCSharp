using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionAtLocation : ActivityConditionBase
{
	private int[] LocationIds = Array.Empty<int>();

	private int StartDate;

	private int EndDate;

	private bool HasDateRange;

	private int[] TimeSlots = Array.Empty<int>();

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		LocationIds = p.GetIntList("LocationIds").ToArray();
		bool flag = p.Has("StartMonth");
		bool flag2 = p.Has("StartDay");
		bool flag3 = p.Has("EndMonth");
		bool flag4 = p.Has("EndDay");
		HasDateRange = flag | flag2 | flag3 | flag4;
		if (HasDateRange && (!flag || !flag2 || !flag3 || !flag4))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("startMonth", p.GetString("StartMonth"));
			buffer[1] = ("startDay", p.GetString("StartDay"));
			buffer[2] = ("endMonth", p.GetString("EndMonth"));
			buffer[3] = ("endDay", p.GetString("EndDay"));
			instance.Error((ELogModule)121, (ELogAuthor)79, "[ActivityCondition] 第二索拉当前所处地点的日期范围参数不完整", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (HasDateRange)
		{
			StartDate = SolarSchoolUtils.ToMonthDay(p.GetInt("StartMonth"), p.GetInt("StartDay"));
			EndDate = SolarSchoolUtils.ToMonthDay(p.GetInt("EndMonth"), p.GetInt("EndDay"));
		}
		TimeSlots = p.GetIntList("TimeSlots").ToArray();
		return true;
	}

	protected override bool OnCheck()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int currentLocationId = instance.MapData.CurrentLocationId;
		bool flag = false;
		int[] locationIds = LocationIds;
		for (int i = 0; i < locationIds.Length; i++)
		{
			if (locationIds[i] == currentLocationId)
			{
				flag = true;
				break;
			}
		}
		if (!flag || !MatchesDateRange(instance.TimeData.Month, instance.TimeData.Day))
		{
			return false;
		}
		int currentSlot = (int)instance.TimeData.CurrentSlot;
		if (TimeSlots.Length != 0 && Array.IndexOf(TimeSlots, 0) < 0)
		{
			return Array.IndexOf(TimeSlots, currentSlot) >= 0;
		}
		return true;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolLocationChanged, OnLocationChanged);
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolLocationChanged, OnLocationChanged);
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
	}

	protected override void OnClear()
	{
		LocationIds = Array.Empty<int>();
		StartDate = 0;
		EndDate = 0;
		HasDateRange = false;
		TimeSlots = Array.Empty<int>();
	}

	private void OnLocationChanged(int locationId)
	{
		FinishExecute();
	}

	private void OnTimeChanged()
	{
		FinishExecute();
	}

	private bool MatchesDateRange(int month, int day)
	{
		if (!HasDateRange)
		{
			return true;
		}
		int num = SolarSchoolUtils.ToMonthDay(month, day);
		if (StartDate > EndDate)
		{
			if (num < StartDate)
			{
				return num <= EndDate;
			}
			return true;
		}
		if (num >= StartDate)
		{
			return num <= EndDate;
		}
		return false;
	}
}
