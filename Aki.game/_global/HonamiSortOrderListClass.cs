using System.Collections.Generic;

public class HonamiSortOrderListClass
{
	private readonly List<int> TempOrderRes = new List<int>();

	private readonly List<bool> OccupyList = new List<bool>();

	private readonly List<List<int>> OutputResult = new List<List<int>>();

	private int CurCacheLength;

	public List<List<int>> GetSortOrderList(int length)
	{
		if (length == CurCacheLength)
		{
			return OutputResult;
		}
		OutputResult.Clear();
		TempOrderRes.Clear();
		OccupyList.Clear();
		for (int i = 0; i < length; i++)
		{
			OccupyList.Add(item: false);
		}
		CreateSortOrder();
		CurCacheLength = length;
		return OutputResult;
	}

	private void CreateSortOrder()
	{
		if (TempOrderRes.Count == OccupyList.Count)
		{
			OutputResult.Add(new List<int>(TempOrderRes));
			return;
		}
		for (int i = 0; i < OccupyList.Count; i++)
		{
			if (!OccupyList[i])
			{
				OccupyList[i] = true;
				TempOrderRes.Add(i);
				CreateSortOrder();
				TempOrderRes.RemoveAt(TempOrderRes.Count - 1);
				OccupyList[i] = false;
			}
		}
	}
}
