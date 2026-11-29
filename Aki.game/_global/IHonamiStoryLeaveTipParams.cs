using System;

public interface IHonamiStoryLeaveTipParams
{
	EHonamiStoryLeaveType LeaveType { get; }

	Action ConfirmCallback { get; }

	Action? CancelCallback { get; }

	bool ShowSafeLeaveUpdate { get; }
}
