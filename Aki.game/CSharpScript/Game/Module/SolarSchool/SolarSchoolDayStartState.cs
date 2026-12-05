using System;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayStartState : ActivityGameplayTurnStateBase<ESolarSchoolStageStateType>
{
	public override void Enter(ESolarSchoolStageStateType? prev)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int dayIndex = instance.TimeData.DayIndex;
		instance.SummaryRecordData.EnsureCurrentMonthStarted(dayIndex);
		instance.ResetScheduleOnWeekStart();
		instance.BuildWorldDataByDayIndex(dayIndex);
		SolarSchoolQuestCenter.Instance.OnDayStart(dayIndex);
		SolarSchoolSpecialBehaviorCenter.Instance.OnDayStart(dayIndex);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("dayIndex", dayIndex);
		buffer[1] = ("instanceId", instance.InstanceId);
		buffer[2] = ("instanceType", instance.InstanceType);
		instance2.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] DayStart", (ReadOnlySpan<(string, object)>)buffer);
		switch (instance.InstanceType)
		{
		case ESolarSchoolInstanceType.Normal:
			instance.ChangeState(ESolarSchoolStageStateType.DayInProgress);
			break;
		case ESolarSchoolInstanceType.Exam:
			instance.ChangeState(ESolarSchoolStageStateType.ExamInProgress);
			break;
		default:
			instance.ChangeState(ESolarSchoolStageStateType.InstanceInProgress);
			break;
		}
	}
}
