using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class ConditionGroupData : UiPopViewData, IViewOpenParamMultipleView
{
	public bool IsMultipleView { get; set; }

	public int ConditionGroupId { get; set; }

	public List<IActivityConditionData> DataList { get; set; }

	public string? TitleId { get; set; }

	public bool IsPreOpen { get; set; }

	public ConditionGroupData(int conditionGroupId, List<IActivityConditionData> dataList, string? titleId = "", bool isPreOpen = false)
	{
		ConditionGroupId = conditionGroupId;
		DataList = dataList;
		TitleId = titleId;
		IsPreOpen = isPreOpen;
		DataList.Sort(SortConditionData);
	}

	private int SortConditionData(IActivityConditionData a, IActivityConditionData b)
	{
		int isFinished = (a.IsFinished ? 1 : 0);
		int isFinished2 = (b.IsFinished ? 1 : 0);
		if (isFinished != isFinished2)
		{
			return isFinished - isFinished2;
		}
		int[] array = new int[2] { a.AccessType, b.AccessType };
		List<int> list = new List<int>();
		int[] array2 = array;
		foreach (int num in array2)
		{
			int item = 2;
			switch (num)
			{
			case 7:
				item = 0;
				break;
			case 16:
				item = 1;
				break;
			}
			list.Add(item);
		}
		return list[0] - list[1];
	}
}
