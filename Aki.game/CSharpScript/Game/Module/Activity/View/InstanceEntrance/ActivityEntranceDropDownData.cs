using System;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceDropDownData
{
	private int DefaultIndex;

	private ActivityEntranceDropDownContentData[] DropDownContentDataList = Array.Empty<ActivityEntranceDropDownContentData>();

	public ActivityEntranceDropDownContentData[] GetDropDownContentDataList()
	{
		return DropDownContentDataList;
	}

	public int GetDefaultIndex()
	{
		return DefaultIndex;
	}

	public void SetDefaultIndex(int index)
	{
		DefaultIndex = index;
	}

	public static ActivityEntranceDropDownData Create(ActivityEntranceDropDownContentData[] dropDownContentDataList, int defaultIndex)
	{
		return new ActivityEntranceDropDownData
		{
			DropDownContentDataList = dropDownContentDataList,
			DefaultIndex = defaultIndex
		};
	}
}
