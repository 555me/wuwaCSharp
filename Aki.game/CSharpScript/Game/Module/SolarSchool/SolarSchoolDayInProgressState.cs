using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayInProgressState : SolarSchoolInProgressStateBase
{
	private int TimeSlotIndex = -1;

	private bool WaitGoOutPhase;

	private IReadOnlyList<SolarSchoolTimeSlot> SlotOrder => SolarSchoolConfig.Instance.GetTimeSlotListOrdered(SolarSchoolGamePlayModel.Instance.ActivityId);

	protected override void OnEnterState(ESolarSchoolStageStateType? prev)
	{
		TimeSlotIndex = -1;
		WaitGoOutPhase = false;
		SolarSchoolTimeData timeData = SolarSchoolGamePlayModel.Instance.TimeData;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("dayIndex", timeData.DayIndex);
		buffer[1] = ("dayType", timeData.GetDayType());
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] DayInProgress 进入", (ReadOnlySpan<(string, object)>)buffer);
		AdvanceToNextTask();
	}

	protected override void OnExitState(ESolarSchoolStageStateType? next)
	{
		WaitGoOutPhase = false;
		TimeSlotIndex = -1;
	}

	private void AdvanceToNextTask()
	{
		if (IsActive && CurrentTask == null)
		{
			TimeSlotIndex++;
			if (TimeSlotIndex >= SlotOrder.Count)
			{
				FinishDay();
			}
			else
			{
				CreateCurrentSlotTask();
			}
		}
	}

	private bool TryEnterWaitGoOutPhase()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (TimeSlotIndex == 0)
		{
			SolarSchoolTimeSlot val = SlotOrder[TimeSlotIndex];
			if (val.Id == 1 && ShouldStartDayAtHome() && instance.GetBehaviorIdBySlot(ESolarSchoolTimeSlot.Day) != 0)
			{
				WaitGoOutPhase = true;
				RunTask(new SolarSchoolWaitGoOutTask
				{
					SlotTag = ESolarSchoolTimeSlot.None
				});
				return true;
			}
		}
		return false;
	}

	private void CreateCurrentSlotTask()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolTimeSlot val = SlotOrder[TimeSlotIndex];
		ESolarSchoolTimeSlot id = (ESolarSchoolTimeSlot)val.Id;
		RunTask(CreateSlotTask(id));
	}

	private SolarSchoolTaskBase CreateSlotTask(ESolarSchoolTimeSlot slot)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		List<SolarSchoolActionBase> list = CreateGoHomeActions(slot);
		int[] slotActions = instance.GetSlotActions(slot);
		foreach (int actionId in slotActions)
		{
			SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(actionId);
			if (solarSchoolActionBase != null)
			{
				list.Add(solarSchoolActionBase);
			}
		}
		bool flag = instance.IsActionSlot(slot);
		int num = 0;
		bool flag2 = false;
		if (flag)
		{
			num = instance.GetBehaviorIdBySlot(slot);
			if (num != 0 && instance.IsBehaviorFatigueOverflow(num))
			{
				int num2 = instance.ScheduleData.ClearNormalFromNow();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("slot", slot);
				buffer[1] = ("behaviorId", num);
				buffer[2] = ("clearedCount", num2);
				instance2.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 排期行为执行前疲劳超标，转自由行动点并清后续普通排期", (ReadOnlySpan<(string, object)>)buffer);
				num = 0;
				flag2 = true;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("slot", slot);
			buffer2[1] = ("scheduledBehaviorId", num);
			buffer2[2] = ("task", (num != 0) ? "Auto(排期)" : "Free(自由)");
			instance3.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 建行动点 Task", (ReadOnlySpan<(string, object)>)buffer2);
			if (num != 0)
			{
				list.AddRange(instance.CreateBehaviorActionSequence(num));
			}
		}
		bool hasContent = flag || list.Count > 0;
		list.InsertRange(0, CreateSlotTransitionActions(slot, hasContent));
		if (TimeSlotIndex == 0)
		{
			SolarSchoolModel.Instance.SetFirstScreenReadyIfNoPreparer(list);
		}
		if (flag && num == 0)
		{
			return new SolarSchoolFreeActionTask(list)
			{
				SlotTag = slot,
				StartAtHome = (!flag2 && slot == ESolarSchoolTimeSlot.Day && ShouldStartDayAtHome()),
				IsFatigueBlocked = flag2
			};
		}
		return new SolarSchoolAutoTimeSlotTask(list)
		{
			SlotTag = slot
		};
	}

	private List<SolarSchoolActionBase> CreateSlotTransitionActions(ESolarSchoolTimeSlot slot, bool hasContent)
	{
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = (int)slot;
		dictionary.Add("SolarSchoolTimeSlot", num.ToString());
		dictionary.Add("SolarSchoolTimeSlotSilent", hasContent ? "0" : "1");
		SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(EActivityActionType.SolarSchoolTimeSlotSwitch, dictionary);
		if (solarSchoolActionBase != null)
		{
			list.Add(solarSchoolActionBase);
		}
		return list;
	}

	private List<SolarSchoolActionBase> CreateGoHomeActions(ESolarSchoolTimeSlot slot)
	{
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (TimeSlotIndex == 0 && ShouldStartDayAtHome())
		{
			SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(EActivityActionType.SolarSchoolGoHome);
			if (solarSchoolActionBase != null)
			{
				list.Add(solarSchoolActionBase);
			}
		}
		return list;
	}

	private bool ShouldStartDayAtHome()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.ShouldReturnDayStart(instance.TimeData.DayIndex))
		{
			if (!instance.IsActionSlot(ESolarSchoolTimeSlot.Day))
			{
				return instance.IsActionSlot(ESolarSchoolTimeSlot.Dusk);
			}
			return true;
		}
		return false;
	}

	protected override void OnTaskFinish(int taskId)
	{
		if (WaitGoOutPhase)
		{
			WaitGoOutPhase = false;
			AdvanceToNextTask();
		}
		else if (!TryEnterWaitGoOutPhase())
		{
			AdvanceToNextTask();
		}
	}

	public override void OnPlayerChooseOption(int locationId, int optionId)
	{
		if (!(CurrentTask is SolarSchoolFreeActionTask solarSchoolFreeActionTask))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("optionId", optionId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前不在自由行动点，无法选选项", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			solarSchoolFreeActionTask.OnPlayerChooseOption(locationId, optionId);
		}
	}

	public override void OnPlayerChooseRoleOption(int roleId, int optionId)
	{
		if (!(CurrentTask is SolarSchoolFreeActionTask solarSchoolFreeActionTask))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("optionId", optionId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前不在自由行动点，无法选角色选项", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			solarSchoolFreeActionTask.OnPlayerChooseRoleOption(roleId, optionId);
		}
	}

	public override void OnPlayerChooseBehavior(int behaviorId)
	{
		if (!(CurrentTask is SolarSchoolFreeActionTask solarSchoolFreeActionTask))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前不在自由行动点，无法选行为", new ReadOnlySpan<(string, object)>(("behaviorId", (object)behaviorId)));
		}
		else
		{
			solarSchoolFreeActionTask.OnPlayerChooseBehavior(behaviorId);
		}
	}

	public override void OnClickMapLocation(int locationId)
	{
		if (!(CurrentTask is SolarSchoolFreeActionTask solarSchoolFreeActionTask))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("locationId", locationId);
			buffer[1] = ("task", CurrentTask?.GetType().Name ?? "null");
			instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前不在自由行动点，忽略点地点", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			solarSchoolFreeActionTask.OnClickMapLocation(locationId);
		}
	}

	public override void OnClickGoOut()
	{
		SolarSchoolTaskBase currentTask = CurrentTask;
		if (!(currentTask is SolarSchoolWaitGoOutTask solarSchoolWaitGoOutTask))
		{
			if (currentTask is SolarSchoolFreeActionTask solarSchoolFreeActionTask)
			{
				solarSchoolFreeActionTask.OnClickGoOut();
			}
			else
			{
				Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当前不在可【外出】的停驻点", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			solarSchoolWaitGoOutTask.OnPlayerEnter();
		}
	}

	public override bool CanPlayerFreeChoose()
	{
		if (IsActive)
		{
			if (CurrentTask is SolarSchoolFreeActionTask solarSchoolFreeActionTask)
			{
				return solarSchoolFreeActionTask.CanChoose;
			}
			return false;
		}
		return false;
	}
}
