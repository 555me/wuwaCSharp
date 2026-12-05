using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Module.VisualNovel;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingTimeSwitchAction : SolarSchoolActionBase
{
	public const string ParamKeyMonth = "Month";

	public const string ParamKeyDay = "Day";

	public const string ParamKeyTimeSlot = "SolarSchoolTimeSlot";

	private int Month;

	private int Day;

	private ESolarSchoolTimeSlot TimeSlot;

	protected override void OnParse(IReadOnlyDictionary<string, string> parameters)
	{
		Month = ActivityActionBase.GetParamInt(parameters, "Month", Month);
		Day = ActivityActionBase.GetParamInt(parameters, "Day", Day);
		TimeSlot = (ESolarSchoolTimeSlot)ActivityActionBase.GetParamInt(parameters, "SolarSchoolTimeSlot", (int)TimeSlot);
	}

	protected override void OnStart()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		ESolarSchoolStageStateType currentStateType = instance.GetCurrentStateType();
		int month = Month;
		bool flag = month >= 1 && month <= 12 && Day >= 1 && Day <= DateTime.DaysInMonth(2000, Month);
		bool flag2 = TimeSlot >= ESolarSchoolTimeSlot.Morning && TimeSlot <= ESolarSchoolTimeSlot.Night;
		if (currentStateType != ESolarSchoolStageStateType.Ending || !flag || !flag2)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("actionId", ActionId);
			buffer[1] = ("state", currentStateType);
			buffer[2] = ("month", Month);
			buffer[3] = ("day", Day);
			buffer[4] = ("timeSlot", TimeSlot);
			instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] EndingTimeSwitchAction 参数或状态非法", (ReadOnlySpan<(string, object)>)buffer);
			MarkFailed();
			return;
		}
		VisualNovelDate visualNovelDate = new VisualNovelDate(Month, Day, (int)TimeSlot);
		if (!instance.TrySetEndingVisualNovelTime(visualNovelDate))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("actionId", ActionId);
			buffer2[1] = ("month", Month);
			buffer2[2] = ("day", Day);
			buffer2[3] = ("timeSlot", TimeSlot);
			instance3.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] EndingTimeSwitchAction 写入结局表现时间失败", (ReadOnlySpan<(string, object)>)buffer2);
			MarkFailed();
		}
		else if (instance.RootViewModel?.PlayEndingTimeTransition?.Invoke(visualNovelDate, MarkDone) != true)
		{
			MarkDone();
		}
	}

	protected override void OnDelete()
	{
		SolarSchoolGamePlayModel.Instance.RootViewModel?.StopTimeSlotTransition?.Invoke();
	}
}
