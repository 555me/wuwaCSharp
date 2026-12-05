using System;
using System.Collections.Generic;

public class PhantomConfirmPopupViewData : IPhantomConfirmPopupViewData
{
	public string Title { get; set; } = "";

	public string SubTitle { get; set; } = "";

	public List<int> PhantomUniqueIdList { get; set; } = new List<int>();

	public Action? OnRight { get; set; }

	public Action? OnMiddle { get; set; }

	public Action? OnLeft { get; set; }

	public string? MiddleTxtKey { get; set; } = "";

	public string? RightTxtKey { get; set; } = "";

	public string? LeftTxtKey { get; set; } = "";
}
