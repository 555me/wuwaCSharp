using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestArrowItemData
{
	public int QuestId;

	public bool HasTopLine;

	public bool HasMiddleLine;

	public bool HasBottomLine;

	public List<SolarSchoolQuestEdgeData> Edges = new List<SolarSchoolQuestEdgeData>();

	public bool HasAnyLine
	{
		get
		{
			if (!HasTopLine && !HasMiddleLine)
			{
				return HasBottomLine;
			}
			return true;
		}
	}
}
