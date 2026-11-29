using System;

public class FilterViewData
{
	public int UniqueId;

	public Action? ConfirmFunction;

	public FilterViewData(int uniqueId, Action? confirmFunction = null)
	{
		UniqueId = uniqueId;
		ConfirmFunction = confirmFunction;
	}
}
