using System;

public class ActivityFunctionAreaParams : IActivityFunctionAreaParams
{
	public string? UnlockBtnTextId { get; set; }

	public string[]? UnlockBtnTextArgs { get; set; }

	public Action? UnlockBtnFunction { get; set; }

	public Func<bool>? BeforePreOpenCheck { get; set; }
}
