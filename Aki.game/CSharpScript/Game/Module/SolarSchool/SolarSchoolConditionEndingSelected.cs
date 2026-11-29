using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionEndingSelected : ActivityConditionBase
{
	private int[] EndingIds = Array.Empty<int>();

	protected override bool OnInitialize(ConditionParams p)
	{
		EndingIds = p.GetIntList("EndingIds").ToArray();
		return true;
	}

	protected override bool OnCheck()
	{
		IReadOnlyList<int> selectedEndingIds = SolarSchoolGamePlayModel.Instance.SelectedEndingIds;
		if (selectedEndingIds.Count == 0)
		{
			return false;
		}
		int[] endingIds = EndingIds;
		foreach (int num in endingIds)
		{
			for (int j = 0; j < selectedEndingIds.Count; j++)
			{
				if (selectedEndingIds[j] == num)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnClear()
	{
		EndingIds = Array.Empty<int>();
	}
}
