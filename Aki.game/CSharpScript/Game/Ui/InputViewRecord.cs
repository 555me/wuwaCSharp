using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public class InputViewRecord
{
	private readonly Dictionary<EUiViewName, int> ViewRecordMap = new Dictionary<EUiViewName, int>();

	public int Add(EUiViewName viewName)
	{
		if (ViewRecordMap.TryGetValue(viewName, out var value))
		{
			int num = value + 1;
			ViewRecordMap[viewName] = num;
			return num;
		}
		ViewRecordMap[viewName] = 1;
		return 1;
	}

	public int Remove(EUiViewName viewName)
	{
		if (!ViewRecordMap.TryGetValue(viewName, out var value))
		{
			return 0;
		}
		int num = value - 1;
		if (num > 0)
		{
			ViewRecordMap[viewName] = num;
		}
		else
		{
			ViewRecordMap.Remove(viewName);
		}
		return num;
	}

	public bool Has(EUiViewName viewName)
	{
		if (!ViewRecordMap.TryGetValue(viewName, out var value))
		{
			return false;
		}
		return value > 0;
	}

	public bool HasAny()
	{
		foreach (int value in ViewRecordMap.Values)
		{
			if (value > 0)
			{
				return true;
			}
		}
		return false;
	}

	public int Size()
	{
		return ViewRecordMap.Count;
	}

	public void Clear()
	{
		ViewRecordMap.Clear();
	}
}
