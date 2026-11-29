using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolPrizeDrawingData
{
	private readonly Dictionary<int, int> DrawnMap = new Dictionary<int, int>();

	private int NoSCount;

	public int GetDrawnCount(int groupId)
	{
		return DrawnMap.GetValueOrDefault(groupId, 0);
	}

	public int AddDrawn(int groupId, int delta)
	{
		int num = (int)Math.Clamp((long)GetDrawnCount(groupId) + (long)delta, 0L, 2147483647L);
		if (num == 0)
		{
			DrawnMap.Remove(groupId);
		}
		else
		{
			DrawnMap[groupId] = num;
		}
		return num;
	}

	public int GetNoSCount()
	{
		return NoSCount;
	}

	public void IncNoSCount()
	{
		NoSCount++;
	}

	public void ResetNoSCount()
	{
		NoSCount = 0;
	}

	public void Clear()
	{
		DrawnMap.Clear();
		NoSCount = 0;
	}
}
