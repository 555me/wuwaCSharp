using System;

public class HonamiStoryLeaveTipParams : IHonamiStoryLeaveTipParams
{
	public EHonamiStoryLeaveType LeaveType { get; set; }

	public Action ConfirmCallback { get; set; }

	public Action? CancelCallback { get; set; }

	public bool ShowSafeLeaveUpdate { get; set; }
}
