using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScheduleBoard
{
	private readonly SolarSchoolSlotCell[,] Cells = new SolarSchoolSlotCell[5, 2];

	private readonly int[] InstanceIds = new int[5];

	private readonly bool[] SkippedWeekdays = new bool[5];

	private bool TryIndex(int weekday, ESolarSchoolTimeSlot slot, out int weekdayIndex, out int slotIndex)
	{
		weekdayIndex = weekday - 1;
		slotIndex = slot switch
		{
			ESolarSchoolTimeSlot.Dusk => 1, 
			ESolarSchoolTimeSlot.Day => 0, 
			_ => -1, 
		};
		if (weekdayIndex >= 0 && weekdayIndex < 5)
		{
			return slotIndex >= 0;
		}
		return false;
	}

	public void Clear()
	{
		Array.Clear(Cells, 0, Cells.Length);
		Array.Clear(InstanceIds, 0, InstanceIds.Length);
		Array.Clear(SkippedWeekdays, 0, SkippedWeekdays.Length);
	}

	public void CopyFrom(SolarSchoolScheduleBoard source)
	{
		if (source != null)
		{
			Array.Copy(source.Cells, Cells, Cells.Length);
			Array.Copy(source.InstanceIds, InstanceIds, InstanceIds.Length);
			Array.Copy(source.SkippedWeekdays, SkippedWeekdays, SkippedWeekdays.Length);
		}
	}

	public bool ContentEquals(SolarSchoolScheduleBoard other)
	{
		if (other == null)
		{
			return false;
		}
		for (int i = 0; i < 5; i++)
		{
			if (InstanceIds[i] != other.InstanceIds[i] || SkippedWeekdays[i] != other.SkippedWeekdays[i])
			{
				return false;
			}
			for (int j = 0; j < 2; j++)
			{
				SolarSchoolSlotCell solarSchoolSlotCell = Cells[i, j];
				SolarSchoolSlotCell solarSchoolSlotCell2 = other.Cells[i, j];
				if (solarSchoolSlotCell.BehaviorId != solarSchoolSlotCell2.BehaviorId || solarSchoolSlotCell.ReplacedLowBehaviorId != solarSchoolSlotCell2.ReplacedLowBehaviorId || solarSchoolSlotCell.FirstWeekday != solarSchoolSlotCell2.FirstWeekday || solarSchoolSlotCell.FromPlayerExecute != solarSchoolSlotCell2.FromPlayerExecute)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void RestoreCell(int weekday, ESolarSchoolTimeSlot slot, SolarSchoolSlotCell cell)
	{
		if (TryIndex(weekday, slot, out var weekdayIndex, out var slotIndex))
		{
			Cells[weekdayIndex, slotIndex] = cell;
		}
	}

	public void SetInstanceId(int weekday, int instanceId)
	{
		if (weekday >= 1 && weekday <= 5)
		{
			InstanceIds[weekday - 1] = instanceId;
		}
	}

	public int GetInstanceId(int weekday)
	{
		if (weekday < 1 || weekday > 5)
		{
			return 0;
		}
		return InstanceIds[weekday - 1];
	}

	public bool IsNormalDay(int weekday)
	{
		int instanceId = GetInstanceId(weekday);
		if (instanceId != 0)
		{
			return instanceId == 1;
		}
		return true;
	}

	public void SetSkippedDay(int weekday, bool isSkipped)
	{
		if (weekday >= 1 && weekday <= 5)
		{
			SkippedWeekdays[weekday - 1] = isSkipped;
		}
	}

	public bool IsSkippedDay(int weekday)
	{
		if (weekday >= 1 && weekday <= 5)
		{
			return SkippedWeekdays[weekday - 1];
		}
		return false;
	}

	public SolarSchoolSlotCell GetCell(int weekday, ESolarSchoolTimeSlot slot)
	{
		if (!TryIndex(weekday, slot, out var weekdayIndex, out var slotIndex))
		{
			return default;
		}
		return Cells[weekdayIndex, slotIndex];
	}

	public int GetScheduledBehaviorId(int weekday, ESolarSchoolTimeSlot slot)
	{
		return GetCell(weekday, slot).BehaviorId;
	}

	public bool IsSlotScheduled(int weekday, ESolarSchoolTimeSlot slot)
	{
		SolarSchoolSlotCell cell = GetCell(weekday, slot);
		if (cell.BehaviorId != 0)
		{
			return !cell.FromPlayerExecute;
		}
		return false;
	}

	public ESolarSchoolBehaviorType? GetSlotBehaviorType(int weekday, ESolarSchoolTimeSlot slot)
	{
		int scheduledBehaviorId = GetScheduledBehaviorId(weekday, slot);
		if (scheduledBehaviorId == 0)
		{
			return null;
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		return SolarSchoolConfig.Instance.GetBehaviorType(activityId, scheduledBehaviorId);
	}

	public bool HasPlayerScheduledBehavior()
	{
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				if (Cells[i, j].BehaviorId == 0)
				{
					continue;
				}
				ESolarSchoolBehaviorType? slotBehaviorTypeByIndex = GetSlotBehaviorTypeByIndex(i, j);
				bool flag;
				if (slotBehaviorTypeByIndex.HasValue)
				{
					ESolarSchoolBehaviorType valueOrDefault = slotBehaviorTypeByIndex.GetValueOrDefault();
					if ((uint)(valueOrDefault - 3) <= 1u)
					{
						flag = true;
						goto IL_0044;
					}
				}
				flag = false;
				goto IL_0044;
				IL_0044:
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckDateValid(SolarSchoolSlotCell cell, ESolarSchoolTimeSlot slot)
	{
		if (cell.FirstWeekday > 0)
		{
			return IsSlotAtOrAfterNow(cell.FirstWeekday, slot);
		}
		return false;
	}

	private bool CanModifySlot(int weekday, ESolarSchoolTimeSlot slot, out ESolarSchoolBehaviorType? type)
	{
		type = GetSlotBehaviorType(weekday, slot);
		switch (type)
		{
		case null:
		case ESolarSchoolBehaviorType.Normal:
			if (IsSlotAtOrAfterNow(weekday, slot))
			{
				return true;
			}
			return false;
		case ESolarSchoolBehaviorType.Special:
			if (CheckDateValid(GetCell(weekday, slot), slot))
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public void PrefillBehavior(int weekday, ESolarSchoolTimeSlot slot, int behaviorId)
	{
		if (TryIndex(weekday, slot, out var weekdayIndex, out var slotIndex) && behaviorId != 0)
		{
			Cells[weekdayIndex, slotIndex] = new SolarSchoolSlotCell
			{
				BehaviorId = behaviorId
			};
		}
	}

	public void RecordExecutedBehavior(int weekday, ESolarSchoolTimeSlot slot, int behaviorId)
	{
		if (TryIndex(weekday, slot, out var weekdayIndex, out var slotIndex) && behaviorId != 0 && Cells[weekdayIndex, slotIndex].BehaviorId == 0)
		{
			Cells[weekdayIndex, slotIndex] = new SolarSchoolSlotCell
			{
				BehaviorId = behaviorId,
				FromPlayerExecute = true
			};
		}
	}

	public bool SetNormalBehavior(int weekday, ESolarSchoolTimeSlot slot, int behaviorId)
	{
		if (!TryIndex(weekday, slot, out var weekdayIndex, out var slotIndex))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("weekday", weekday);
			buffer[1] = ("slot", slot);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 排期格非法(星期非 1~5 或非白天/放学后列)", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!CanModifySlot(weekday, slot, out var type))
		{
			return false;
		}
		if (type == ESolarSchoolBehaviorType.Special)
		{
			RemoveSpecialBehavior(Cells[weekdayIndex, slotIndex].BehaviorId);
		}
		Cells[weekdayIndex, slotIndex] = ((behaviorId == 0) ? default(SolarSchoolSlotCell) : new SolarSchoolSlotCell
		{
			BehaviorId = behaviorId
		});
		return true;
	}

	public bool CanSetSpecialBehavior(int specialBehaviorId, ESolarSchoolTimeSlot slot, int[] weekdays, out int firstWeekday)
	{
		firstWeekday = 0;
		if (specialBehaviorId == 0 || weekdays == null || weekdays.Length == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 置入特批参数非法", new ReadOnlySpan<(string, object)>(("specialBehaviorId", (object)specialBehaviorId)));
			return false;
		}
		firstWeekday = int.MaxValue;
		int[] array = weekdays;
		foreach (int num in array)
		{
			if (!TryIndex(num, slot, out var _, out var _))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("specialBehaviorId", specialBehaviorId);
				buffer[1] = ("weekday", num);
				buffer[2] = ("slot", slot);
				instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 置入特批：格非法", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			if (num < firstWeekday)
			{
				firstWeekday = num;
			}
		}
		if (!IsSlotAtOrAfterNow(firstWeekday, slot))
		{
			return false;
		}
		array = weekdays;
		foreach (int weekday in array)
		{
			if (!IsNormalDay(weekday))
			{
				return false;
			}
			ESolarSchoolBehaviorType? slotBehaviorType = GetSlotBehaviorType(weekday, slot);
			if (slotBehaviorType == ESolarSchoolBehaviorType.Fixed)
			{
				return false;
			}
			if (slotBehaviorType == ESolarSchoolBehaviorType.Special && !CheckDateValid(GetCell(weekday, slot), slot))
			{
				return false;
			}
		}
		return true;
	}

	public bool SetSpecialBehavior(int specialBehaviorId, ESolarSchoolTimeSlot slot, int[] weekdays, bool isPreview = false)
	{
		if (!CanSetSpecialBehavior(specialBehaviorId, slot, weekdays, out var firstWeekday))
		{
			return false;
		}
		int[] array = weekdays;
		foreach (int weekday in array)
		{
			TryIndex(weekday, slot, out var weekdayIndex, out var slotIndex);
			SolarSchoolSlotCell solarSchoolSlotCell = Cells[weekdayIndex, slotIndex];
			if (solarSchoolSlotCell.FirstWeekday > 0)
			{
				RemoveSpecialBehavior(solarSchoolSlotCell.BehaviorId, isPreview);
			}
		}
		array = weekdays;
		foreach (int weekday2 in array)
		{
			TryIndex(weekday2, slot, out var weekdayIndex2, out var slotIndex2);
			int replacedLowBehaviorId = ((GetSlotBehaviorType(weekday2, slot) == ESolarSchoolBehaviorType.Low) ? Cells[weekdayIndex2, slotIndex2].BehaviorId : 0);
			Cells[weekdayIndex2, slotIndex2] = new SolarSchoolSlotCell
			{
				BehaviorId = specialBehaviorId,
				ReplacedLowBehaviorId = replacedLowBehaviorId,
				FirstWeekday = firstWeekday
			};
		}
		if (!isPreview)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("specialBehaviorId", specialBehaviorId);
			buffer[1] = ("slot", slot);
			buffer[2] = ("firstWeekday", firstWeekday);
			buffer[3] = ("weekdays", string.Join(",", weekdays));
			instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 置入特批", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	public bool RemoveSpecialBehavior(int specialBehaviorId, bool isPreview = false)
	{
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		if (SolarSchoolConfig.Instance.GetBehaviorType(activityId, specialBehaviorId) != ESolarSchoolBehaviorType.Special)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				SolarSchoolSlotCell cell = Cells[i, j];
				if (cell.BehaviorId == specialBehaviorId)
				{
					if (!CheckDateValid(cell, SlotByIndex(j)))
					{
						return false;
					}
					Cells[i, j] = ((cell.ReplacedLowBehaviorId != 0) ? new SolarSchoolSlotCell
					{
						BehaviorId = cell.ReplacedLowBehaviorId
					} : default(SolarSchoolSlotCell));
					num++;
				}
			}
		}
		if (!isPreview)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("specialBehaviorId", specialBehaviorId);
			buffer[1] = ("clearedCells", num);
			instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 移除特批", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	public void ResetEditable()
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				SolarSchoolSlotCell cell = Cells[i, j];
				if (cell.BehaviorId != 0 && GetSlotBehaviorTypeByIndex(i, j) == ESolarSchoolBehaviorType.Special && CheckDateValid(cell, SlotByIndex(j)))
				{
					hashSet.Add(cell.BehaviorId);
				}
			}
		}
		foreach (int item in hashSet)
		{
			RemoveSpecialBehavior(item);
		}
		int num = ClearNormalFromNow();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("clearedSpecials", hashSet.Count);
		buffer[1] = ("clearedNormal", num);
		instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 重置排期", (ReadOnlySpan<(string, object)>)buffer);
	}

	public int ClearNormalFromNow()
	{
		int num = 0;
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				int weekday = i + 1;
				ESolarSchoolTimeSlot slot = SlotByIndex(j);
				if (GetSlotBehaviorType(weekday, slot) == ESolarSchoolBehaviorType.Normal && IsSlotAtOrAfterNow(weekday, slot))
				{
					Cells[i, j] = default;
					num++;
				}
			}
		}
		return num;
	}

	public bool CanRemoveSlot(int weekday, ESolarSchoolTimeSlot slot)
	{
		return GetSlotBehaviorType(weekday, slot) switch
		{
			ESolarSchoolBehaviorType.Normal => IsSlotAtOrAfterNow(weekday, slot), 
			ESolarSchoolBehaviorType.Special => CheckDateValid(GetCell(weekday, slot), slot), 
			_ => false, 
		};
	}

	public bool IsSlotAtOrAfterNow(int weekday, ESolarSchoolTimeSlot slot)
	{
		return SolarSchoolGamePlayModel.Instance.TimeData.IsSlotAtOrAfterNow(weekday, slot);
	}

	private ESolarSchoolTimeSlot SlotByIndex(int slotIndex)
	{
		if (slotIndex != 0)
		{
			return ESolarSchoolTimeSlot.Dusk;
		}
		return ESolarSchoolTimeSlot.Day;
	}

	private int IndexBySlot(ESolarSchoolTimeSlot slot)
	{
		return (slot != ESolarSchoolTimeSlot.Day) ? 1 : 0;
	}

	private ESolarSchoolBehaviorType? GetSlotBehaviorTypeByIndex(int weekdayIndex, int slotIndex)
	{
		return GetSlotBehaviorType(weekdayIndex + 1, SlotByIndex(slotIndex));
	}

	private int GetMaxFatigue()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(ESolarSchoolSecondAttr.Fatigue);
		if (!attrConfig.HasValue)
		{
			return int.MaxValue;
		}
		SolarSchoolAttr valueOrDefault = attrConfig.GetValueOrDefault();
		return valueOrDefault.MaxValue;
	}

	private int GetMinFatigue()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(ESolarSchoolSecondAttr.Fatigue);
		if (!attrConfig.HasValue)
		{
			return 0;
		}
		SolarSchoolAttr valueOrDefault = attrConfig.GetValueOrDefault();
		return valueOrDefault.MinValue;
	}

	private int GetSlotFatigueDelta(int weekday, ESolarSchoolTimeSlot slot)
	{
		int scheduledBehaviorId = GetScheduledBehaviorId(weekday, slot);
		if (scheduledBehaviorId != 0)
		{
			return SolarSchoolGamePlayModel.Instance.GetBehaviorFatigueDelta(scheduledBehaviorId);
		}
		return 0;
	}

	private SolarSchoolScheduleBoard CreatePreview()
	{
		SolarSchoolScheduleBoard solarSchoolScheduleBoard = new SolarSchoolScheduleBoard();
		solarSchoolScheduleBoard.CopyFrom(this);
		return solarSchoolScheduleBoard;
	}

	private int AccumulateFatigue(out int overflowWeekday, out ESolarSchoolTimeSlot overflowSlot)
	{
		int maxFatigue = GetMaxFatigue();
		int minFatigue = GetMinFatigue();
		int num = SolarSchoolGamePlayModel.Instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Fatigue);
		overflowWeekday = 0;
		overflowSlot = ESolarSchoolTimeSlot.None;
		for (int i = 1; i <= 5; i++)
		{
			if (!IsNormalDay(i))
			{
				continue;
			}
			for (int j = 0; j < 2; j++)
			{
				ESolarSchoolTimeSlot eSolarSchoolTimeSlot = SlotByIndex(j);
				if (IsSlotAtOrAfterNow(i, eSolarSchoolTimeSlot))
				{
					num += GetSlotFatigueDelta(i, eSolarSchoolTimeSlot);
					if (num > maxFatigue && overflowWeekday == 0)
					{
						overflowWeekday = i;
						overflowSlot = eSolarSchoolTimeSlot;
					}
					num = Math.Clamp(num, minFatigue, maxFatigue);
				}
			}
		}
		return num;
	}

	public int GetProjectedFatigue()
	{
		int overflowWeekday;
		ESolarSchoolTimeSlot overflowSlot;
		return AccumulateFatigue(out overflowWeekday, out overflowSlot);
	}

	public Dictionary<ESolarSchoolSecondAttr, int> GetProjectedAttrDeltas()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = new Dictionary<ESolarSchoolSecondAttr, int>();
		for (int i = 1; i <= 5; i++)
		{
			if (!IsNormalDay(i))
			{
				continue;
			}
			for (int j = 0; j < 2; j++)
			{
				ESolarSchoolTimeSlot slot = SlotByIndex(j);
				if (!IsSlotAtOrAfterNow(i, slot))
				{
					continue;
				}
				int scheduledBehaviorId = GetScheduledBehaviorId(i, slot);
				if (scheduledBehaviorId == 0)
				{
					continue;
				}
				Nullable currentLevelRow = instance.PlayerData.GetCurrentLevelRow(scheduledBehaviorId);
				if (!currentLevelRow.HasValue)
				{
					continue;
				}
				foreach (var behaviorSuccessAttrDelta in instance.GetBehaviorSuccessAttrDeltas(currentLevelRow.Value))
				{
					ESolarSchoolSecondAttr item = behaviorSuccessAttrDelta.Attr;
					int item2 = behaviorSuccessAttrDelta.Delta;
					dictionary[item] = dictionary.GetValueOrDefault(item, 0) + item2;
				}
			}
		}
		return dictionary;
	}

	private bool IsOverflow(out int overflowWeekday, out ESolarSchoolTimeSlot overflowSlot)
	{
		AccumulateFatigue(out overflowWeekday, out overflowSlot);
		return overflowWeekday != 0;
	}

	public bool CanPlaceNormal(int behaviorId, int weekday, ESolarSchoolTimeSlot slot)
	{
		SolarSchoolScheduleBoard solarSchoolScheduleBoard = CreatePreview();
		int overflowWeekday;
		ESolarSchoolTimeSlot overflowSlot;
		if (solarSchoolScheduleBoard.SetNormalBehavior(weekday, slot, behaviorId))
		{
			return !solarSchoolScheduleBoard.IsOverflow(out overflowWeekday, out overflowSlot);
		}
		return true;
	}

	public bool CanPlaceSpecial(int behaviorId, ESolarSchoolTimeSlot slot, int[] weekdays)
	{
		if (weekdays == null || weekdays.Length == 0)
		{
			return true;
		}
		SolarSchoolScheduleBoard solarSchoolScheduleBoard = CreatePreview();
		int overflowWeekday;
		ESolarSchoolTimeSlot overflowSlot;
		if (solarSchoolScheduleBoard.SetSpecialBehavior(behaviorId, slot, weekdays, isPreview: true))
		{
			return !solarSchoolScheduleBoard.IsOverflow(out overflowWeekday, out overflowSlot);
		}
		return true;
	}

	public int TrimOverflow()
	{
		int num = 0;
		int overflowWeekday;
		ESolarSchoolTimeSlot overflowSlot;
		while (IsOverflow(out overflowWeekday, out overflowSlot) && TryRemoveLatestCostlySlot(overflowWeekday, overflowSlot))
		{
			num++;
		}
		if (num > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("trimmedCount", num);
			buffer[1] = ("projectedFatigue", GetProjectedFatigue());
			buffer[2] = ("maxFatigue", GetMaxFatigue());
			instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 疲劳超标，裁剪排期", (ReadOnlySpan<(string, object)>)buffer);
		}
		return num;
	}

	private bool TryRemoveLatestCostlySlot(int limitWeekday, ESolarSchoolTimeSlot limitSlot)
	{
		for (int num = limitWeekday; num >= 1; num--)
		{
			if (IsNormalDay(num))
			{
				for (int num2 = ((num != limitWeekday) ? 1 : IndexBySlot(limitSlot)); num2 >= 0; num2--)
				{
					ESolarSchoolTimeSlot slot = SlotByIndex(num2);
					if (CanRemoveSlot(num, slot) && GetSlotFatigueDelta(num, slot) > 0)
					{
						if (GetSlotBehaviorType(num, slot) != ESolarSchoolBehaviorType.Special)
						{
							return SetNormalBehavior(num, slot, 0);
						}
						return RemoveSpecialBehavior(GetScheduledBehaviorId(num, slot));
					}
				}
			}
		}
		return false;
	}
}
