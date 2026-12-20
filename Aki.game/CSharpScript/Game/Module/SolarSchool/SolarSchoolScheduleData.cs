using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleData : SolarSchoolRecordBase
{
	private readonly SolarSchoolScheduleBoard CurWeekBoard = new SolarSchoolScheduleBoard();

	private readonly List<SolarSchoolScheduleBoard> HistoryWeeks = new List<SolarSchoolScheduleBoard>();

	private static readonly IReadOnlyList<ESolarSchoolTimeSlot> SaveSlots = new _003C_003Ez__ReadOnlyArray<ESolarSchoolTimeSlot>(new ESolarSchoolTimeSlot[2]
	{
		ESolarSchoolTimeSlot.Day,
		ESolarSchoolTimeSlot.Dusk
	});

	public int HistoryWeekCount => HistoryWeeks.Count;

	public bool HasLastWeekData => HasHistoryWeek(1);

	public void Clear()
	{
		CurWeekBoard.Clear();
	}

	public SolarSchoolScheduleBoard CreateDraft()
	{
		SolarSchoolScheduleBoard solarSchoolScheduleBoard = new SolarSchoolScheduleBoard();
		solarSchoolScheduleBoard.CopyFrom(CurWeekBoard);
		return solarSchoolScheduleBoard;
	}

	public void ApplyDraft(SolarSchoolScheduleBoard draft)
	{
		CurWeekBoard.CopyFrom(draft);
	}

	public void SaveDataForHistory()
	{
		SolarSchoolScheduleBoard solarSchoolScheduleBoard = new SolarSchoolScheduleBoard();
		solarSchoolScheduleBoard.CopyFrom(CurWeekBoard);
		HistoryWeeks.Insert(0, solarSchoolScheduleBoard);
		while (HistoryWeeks.Count > 3)
		{
			HistoryWeeks.RemoveAt(HistoryWeeks.Count - 1);
		}
	}

	public bool HasHistoryWeek(int weeksAgo)
	{
		if (weeksAgo >= 1)
		{
			return weeksAgo <= HistoryWeeks.Count;
		}
		return false;
	}

	public SolarSchoolSlotCell GetHistoryCell(int weeksAgo, int weekday, ESolarSchoolTimeSlot slot)
	{
		if (!HasHistoryWeek(weeksAgo))
		{
			return default;
		}
		return HistoryWeeks[weeksAgo - 1].GetCell(weekday, slot);
	}

	public int GetHistoryBehaviorId(int weeksAgo, int weekday, ESolarSchoolTimeSlot slot)
	{
		return GetHistoryCell(weeksAgo, weekday, slot).BehaviorId;
	}

	public SolarSchoolSlotCell GetLastWeekCell(int weekday, ESolarSchoolTimeSlot slot)
	{
		return GetHistoryCell(1, weekday, slot);
	}

	public int GetLastWeekBehaviorId(int weekday, ESolarSchoolTimeSlot slot)
	{
		return GetHistoryBehaviorId(1, weekday, slot);
	}

	public int CalcInstanceIdByDayIndex(int dayIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		Nullable calendarDay = SolarSchoolConfig.Instance.GetCalendarDay(activityId, dayIndex);
		if (!calendarDay.HasValue)
		{
			return 1;
		}
		SolarSchoolCalendar value = calendarDay.Value;
		int instanceId = value.InstanceId;
		if (instanceId != 0)
		{
			return instanceId;
		}
		return 1;
	}

	public void SaveWeekInstanceIds(int mondayDayIndex)
	{
		for (int i = 1; i <= 5; i++)
		{
			CurWeekBoard.SetInstanceId(i, CalcInstanceIdByDayIndex(mondayDayIndex + i - 1));
		}
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 定格本周副本日", new ReadOnlySpan<(string, object)>(("mondayDayIndex", (object)mondayDayIndex)));
	}

	public void EnsureWeekInstanceIdsSaved(int mondayDayIndex)
	{
		for (int i = 1; i <= 5; i++)
		{
			if (CurWeekBoard.GetInstanceId(i) != 0)
			{
				return;
			}
		}
		SaveWeekInstanceIds(mondayDayIndex);
	}

	public int GetWeekInstanceId(int weekOffset, int weekday)
	{
		if (weekday >= 1 && weekday <= 5)
		{
			if (weekOffset == 0)
			{
				return CurWeekBoard.GetInstanceId(weekday);
			}
			if (weekOffset < 0 && HasHistoryWeek(-weekOffset))
			{
				return HistoryWeeks[-weekOffset - 1].GetInstanceId(weekday);
			}
		}
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.CurrentMondayDayIndex + weekOffset * 7 + (weekday - 1);
		return CalcInstanceIdByDayIndex(dayIndex);
	}

	public bool IsNormalDay(int weekOffset, int weekday)
	{
		int weekInstanceId = GetWeekInstanceId(weekOffset, weekday);
		if (weekInstanceId != 0)
		{
			return weekInstanceId == 1;
		}
		return true;
	}

	public int GetInstanceIdByDayIndex(int dayIndex)
	{
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		int mondayDayIndex = timeData.GetMondayDayIndex(dayIndex);
		int weekOffset = (mondayDayIndex - timeData.CurrentMondayDayIndex) / 7;
		return GetWeekInstanceId(weekOffset, dayIndex - mondayDayIndex + 1);
	}

	public bool IsNormalDayByDayIndex(int dayIndex)
	{
		int instanceIdByDayIndex = GetInstanceIdByDayIndex(dayIndex);
		if (instanceIdByDayIndex != 0)
		{
			return instanceIdByDayIndex == 1;
		}
		return true;
	}

	public bool IsSkippedDay(int weekOffset, int weekday)
	{
		if (weekOffset == 0)
		{
			return CurWeekBoard.IsSkippedDay(weekday);
		}
		if (weekOffset < 0 && HasHistoryWeek(-weekOffset))
		{
			return HistoryWeeks[-weekOffset - 1].IsSkippedDay(weekday);
		}
		return false;
	}

	public SolarSchoolSlotCell GetCell(int weekday, ESolarSchoolTimeSlot slot)
	{
		return CurWeekBoard.GetCell(weekday, slot);
	}

	public int GetScheduledBehaviorId(int weekday, ESolarSchoolTimeSlot slot)
	{
		return CurWeekBoard.GetScheduledBehaviorId(weekday, slot);
	}

	public bool IsSlotScheduled(int weekday, ESolarSchoolTimeSlot slot)
	{
		return CurWeekBoard.IsSlotScheduled(weekday, slot);
	}

	public ESolarSchoolBehaviorType? GetSlotBehaviorType(int weekday, ESolarSchoolTimeSlot slot)
	{
		return CurWeekBoard.GetSlotBehaviorType(weekday, slot);
	}

	public bool HasPlayerScheduledBehavior()
	{
		return CurWeekBoard.HasPlayerScheduledBehavior();
	}

	public void RecordSkippedDay(int dayIndex)
	{
		CurWeekBoard.SetSkippedDay(SolarSchoolUtils.GetWeekday(dayIndex), isSkipped: true);
	}

	public void PrefillBehavior(int weekday, ESolarSchoolTimeSlot slot, int behaviorId)
	{
		CurWeekBoard.PrefillBehavior(weekday, slot, behaviorId);
	}

	public void RecordExecutedBehavior(int weekday, ESolarSchoolTimeSlot slot, int behaviorId)
	{
		CurWeekBoard.RecordExecutedBehavior(weekday, slot, behaviorId);
	}

	public bool SetNormalBehavior(int weekday, ESolarSchoolTimeSlot slot, int behaviorId)
	{
		return CurWeekBoard.SetNormalBehavior(weekday, slot, behaviorId);
	}

	public bool SetSpecialBehavior(int specialBehaviorId, ESolarSchoolTimeSlot slot, int[] weekdays)
	{
		return CurWeekBoard.SetSpecialBehavior(specialBehaviorId, slot, weekdays);
	}

	public bool RemoveSpecialBehavior(int specialBehaviorId)
	{
		return CurWeekBoard.RemoveSpecialBehavior(specialBehaviorId);
	}

	public int ClearNormalFromNow()
	{
		return CurWeekBoard.ClearNormalFromNow();
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		SolarSchoolScheduleDataPb val = SolarSchoolScheduleDataPb.Create();
		foreach (SolarSchoolScheduleBoard historyWeek in HistoryWeeks)
		{
			val.History.Add(SerializeBoard(historyWeek));
		}
		gameData.Schedule = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		CurWeekBoard.Clear();
		HistoryWeeks.Clear();
		if (gameData.Schedule == null)
		{
			return;
		}
		foreach (SolarSchoolWeekSchedulePb item in gameData.Schedule.History)
		{
			SolarSchoolScheduleBoard solarSchoolScheduleBoard = new SolarSchoolScheduleBoard();
			DeserializeBoard(item, solarSchoolScheduleBoard);
			HistoryWeeks.Add(solarSchoolScheduleBoard);
		}
	}

	private SolarSchoolWeekSchedulePb SerializeBoard(SolarSchoolScheduleBoard board)
	{
		SolarSchoolWeekSchedulePb val = SolarSchoolWeekSchedulePb.Create();
		for (int i = 1; i <= 5; i++)
		{
			foreach (ESolarSchoolTimeSlot saveSlot in SaveSlots)
			{
				SolarSchoolSlotCell cell = board.GetCell(i, saveSlot);
				if (cell.BehaviorId != 0)
				{
					SolarSchoolSlotCellPb val2 = SolarSchoolSlotCellPb.Create();
					val2.Weekday = i;
					val2.Slot = (int)saveSlot;
					val2.BehaviorId = cell.BehaviorId;
					val2.ReplacedLowBehaviorId = cell.ReplacedLowBehaviorId;
					val2.FirstWeekday = cell.FirstWeekday;
					val.Cell.Add(val2);
				}
			}
			val.InstanceId.Add(board.GetInstanceId(i));
			if (board.IsSkippedDay(i))
			{
				val.SkippedWeekday.Add(i);
			}
		}
		return val;
	}

	private void DeserializeBoard(SolarSchoolWeekSchedulePb weekPb, SolarSchoolScheduleBoard board)
	{
		foreach (SolarSchoolSlotCellPb item in weekPb.Cell)
		{
			board.RestoreCell(item.Weekday, (ESolarSchoolTimeSlot)item.Slot, new SolarSchoolSlotCell
			{
				BehaviorId = item.BehaviorId,
				ReplacedLowBehaviorId = item.ReplacedLowBehaviorId,
				FirstWeekday = item.FirstWeekday
			});
		}
		int num = Math.Min(weekPb.InstanceId.Count, 5);
		for (int i = 0; i < num; i++)
		{
			board.SetInstanceId(i + 1, weekPb.InstanceId[i]);
		}
		foreach (int item2 in weekPb.SkippedWeekday)
		{
			board.SetSkippedDay(item2, isSkipped: true);
		}
	}
}
