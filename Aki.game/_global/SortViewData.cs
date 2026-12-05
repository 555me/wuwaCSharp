using System;

public class SortViewData
{
	public int UniqueId;

	public Action ConfirmFunction;

	public SortViewData(int uniqueId, Action confirmFunction)
	{
		UniqueId = uniqueId;
		ConfirmFunction = confirmFunction;
	}
}
