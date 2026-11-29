using System;

public interface IActivityFunctionAreaParams
{
	string UnlockBtnTextId { get; set; }

	string[] UnlockBtnTextArgs { get; set; }

	Action UnlockBtnFunction { get; set; }

	Func<bool> BeforePreOpenCheck { get; set; }
}
