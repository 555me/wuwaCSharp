using System;
using System.Collections.Generic;

public interface IPhantomConfirmPopupViewData
{
	string Title { get; set; }

	string SubTitle { get; set; }

	List<int> PhantomUniqueIdList { get; set; }

	Action? OnRight { get; set; }

	Action? OnMiddle { get; set; }

	Action? OnLeft { get; set; }

	string? MiddleTxtKey { get; set; }

	string? RightTxtKey { get; set; }

	string? LeftTxtKey { get; set; }
}
