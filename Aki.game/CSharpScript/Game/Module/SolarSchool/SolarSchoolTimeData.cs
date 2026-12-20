using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTimeData : SolarSchoolRecordBase
{
	private const int MaxTimeChangedEmitRounds = 8;

	private bool IsEmittingTimeChanged;

	private bool HasPendingTimeChanged;

	public int DayIndex { get; private set; } = 1;

	public ESolarSchoolTimeSlot CurrentSlot { get; private set; } = ESolarSchoolTimeSlot.Morning;

	public ESolarSchoolTimeSlot DisplaySlot { get; private set; } = ESolarSchoolTimeSlot.Morning;

	public ESolarSchoolMapTimePhase CurrentMapTimePhase => GetMapTimePhase(CurrentSlot);

	public ESolarSchoolMapTimePhase DisplayMapTimePhase => GetMapTimePhase(DisplaySlot);

	private DateTime CurrentDate => SolarSchoolUtils.GetDate(DayIndex);

	public int Month => CurrentDate.Month;

	public int Day => CurrentDate.Day;

	public DayOfWeek DayOfWeek => CurrentDate.DayOfWeek;

	public int CurrentWeekday => GetWeekday(DayIndex);

	public int CurrentMondayDayIndex => GetMondayDayIndex(DayIndex);

	public static ESolarSchoolMapTimePhase GetMapTimePhase(ESolarSchoolTimeSlot slot)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable timeSlot = SolarSchoolConfig.Instance.GetTimeSlot(slot);
		if (!timeSlot.HasValue)
		{
			return ESolarSchoolMapTimePhase.Day;
		}
		SolarSchoolTimeSlot valueOrDefault = timeSlot.GetValueOrDefault();
		return (ESolarSchoolMapTimePhase)valueOrDefault.MapTimePhase;
	}

	public static bool UseNightPic(ESolarSchoolTimeSlot slot)
	{
		return GetMapTimePhase(slot) == ESolarSchoolMapTimePhase.Dusk;
	}

	public void Reset()
	{
		DayIndex = 1;
		CurrentSlot = ESolarSchoolTimeSlot.Morning;
		DisplaySlot = ESolarSchoolTimeSlot.Morning;
	}

	public void NextDay()
	{
		AdvanceDays(1);
	}

	public void AdvanceDays(int days)
	{
		if (days <= 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 推进天数失败：days 必须大于 0", new ReadOnlySpan<(string, object)>(("days", (object)days)));
			return;
		}
		DayIndex += days;
		CurrentSlot = ESolarSchoolTimeSlot.Morning;
		DisplaySlot = ESolarSchoolTimeSlot.Morning;
		EmitTimeChanged();
	}

	internal void SetSkippedDayEnd(int dayIndex)
	{
		DayIndex = dayIndex;
		CurrentSlot = ESolarSchoolTimeSlot.Night;
		DisplaySlot = ESolarSchoolTimeSlot.Night;
	}

	public void SetEndingDayIndex(int dayIndex)
	{
		if (DayIndex != dayIndex)
		{
			DayIndex = dayIndex;
			CurrentSlot = ESolarSchoolTimeSlot.Morning;
			DisplaySlot = ESolarSchoolTimeSlot.Morning;
			EmitTimeChanged();
		}
	}

	[Conditional("DEBUG")]
	public void GMSetDayIndex(int dayIndex)
	{
	}

	public void SetTimeSlot(ESolarSchoolTimeSlot slot, bool syncDisplay = true)
	{
		bool flag = false;
		if (syncDisplay && DisplaySlot != slot)
		{
			DisplaySlot = slot;
			flag = true;
		}
		if (CurrentSlot != slot)
		{
			CurrentSlot = slot;
			flag = true;
		}
		if (flag)
		{
			EmitTimeChanged();
		}
	}

	public void SyncDisplaySlot()
	{
		if (DisplaySlot != CurrentSlot)
		{
			DisplaySlot = CurrentSlot;
			EmitTimeChanged();
		}
	}

	public void NextSlot()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolTimeSlot> timeSlotListOrdered = SolarSchoolConfig.Instance.GetTimeSlotListOrdered(SolarSchoolGamePlayModel.Instance.ActivityId);
		for (int i = 0; i < timeSlotListOrdered.Count - 1; i++)
		{
			SolarSchoolTimeSlot val = timeSlotListOrdered[i];
			if (val.Id == (int)CurrentSlot)
			{
				val = timeSlotListOrdered[i + 1];
				SetTimeSlot((ESolarSchoolTimeSlot)val.Id);
				break;
			}
		}
	}

	private void EmitTimeChanged()
	{
		if (IsEmittingTimeChanged)
		{
			HasPendingTimeChanged = true;
			return;
		}
		IsEmittingTimeChanged = true;
		try
		{
			int num = 1;
			while (true)
			{
				HasPendingTimeChanged = false;
				EventSystem.Instance.Emit(EEventName.SolarSchoolTimeChanged);
				if (!HasPendingTimeChanged)
				{
					return;
				}
				if (num >= 8)
				{
					break;
				}
				num++;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("dayIndex", DayIndex);
			buffer[1] = ("currentSlot", CurrentSlot);
			buffer[2] = ("displaySlot", DisplaySlot);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] TimeChanged 补发轮数超限，检查监听链是否每轮都在改时间", (ReadOnlySpan<(string, object)>)buffer);
		}
		finally
		{
			IsEmittingTimeChanged = false;
			HasPendingTimeChanged = false;
		}
	}

	public int GetWeekday(int dayIndex)
	{
		return SolarSchoolUtils.GetWeekday(dayIndex);
	}

	public bool IsSlotAtOrAfterNow(int weekday, ESolarSchoolTimeSlot slot)
	{
		if (weekday != CurrentWeekday)
		{
			return weekday > CurrentWeekday;
		}
		return GetSlotOrder(slot) >= GetSlotOrder(CurrentSlot);
	}

	private int GetSlotOrder(ESolarSchoolTimeSlot slot)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable timeSlot = SolarSchoolConfig.Instance.GetTimeSlot(slot);
		if (!timeSlot.HasValue)
		{
			return (int)slot;
		}
		SolarSchoolTimeSlot valueOrDefault = timeSlot.GetValueOrDefault();
		return valueOrDefault.Order;
	}

	public int GetMondayDayIndex(int dayIndex)
	{
		return SolarSchoolUtils.GetMondayDayIndex(dayIndex);
	}

	public int GetCurrentWeek()
	{
		return GetWeek(DayIndex);
	}

	public int GetWeek(int dayIndex)
	{
		int num = Math.Max(1, dayIndex);
		int firstMondayDayIndex = SolarSchoolUtils.GetFirstMondayDayIndex();
		if (num < firstMondayDayIndex)
		{
			return 1;
		}
		return (num - firstMondayDayIndex) / 7 + 2;
	}

	public (int Month, int Day) GetMonthDay(int dayIndex)
	{
		return SolarSchoolUtils.GetMonthDay(dayIndex);
	}

	public ESolarSchoolDayType GetDayType()
	{
		return SolarSchoolUtils.GetDayType(DayIndex);
	}

	public bool IsWeekend()
	{
		return GetDayType() == ESolarSchoolDayType.Weekend;
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		SolarSchoolTimeDataPb val = SolarSchoolTimeDataPb.Create();
		val.DayIndex = DayIndex;
		gameData.Time = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		Reset();
		if (gameData.Time != null)
		{
			DayIndex = gameData.Time.DayIndex;
		}
	}
}
