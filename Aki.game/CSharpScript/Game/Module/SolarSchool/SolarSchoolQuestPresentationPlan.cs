using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolQuestPresentationPlan
{
	public IReadOnlyList<int> AppearingQuestIds { get; }

	public IReadOnlyList<int> UnlockingQuestIds { get; }

	public IReadOnlyList<SolarSchoolQuestLinePlan> Lines { get; }

	public int LocateQuestId
	{
		get
		{
			if (AppearingQuestIds.Count <= 0)
			{
				if (UnlockingQuestIds.Count <= 0)
				{
					return 0;
				}
				return UnlockingQuestIds[0];
			}
			return AppearingQuestIds[0];
		}
	}

	public bool HasChanges
	{
		get
		{
			if (AppearingQuestIds.Count <= 0)
			{
				return UnlockingQuestIds.Count > 0;
			}
			return true;
		}
	}

	private SolarSchoolQuestPresentationPlan(IReadOnlyList<int> appearingQuestIds, IReadOnlyList<int> unlockingQuestIds, IReadOnlyList<SolarSchoolQuestLinePlan> lines)
	{
		AppearingQuestIds = appearingQuestIds;
		UnlockingQuestIds = unlockingQuestIds;
		Lines = lines;
	}

	public static SolarSchoolQuestPresentationPlan Build(IReadOnlyList<SolarSchoolQuestColumnData> columns, IReadOnlyDictionary<int, SolarSchoolQuestPresentationState> states)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (SolarSchoolQuestColumnData column in columns)
		{
			foreach (SolarSchoolQuestArrowItemData arrow in column.ArrowList)
			{
				SolarSchoolQuestPresentationState solarSchoolQuestPresentationState = states[arrow.QuestId];
				if (solarSchoolQuestPresentationState.IsShowing && !solarSchoolQuestPresentationState.IsExpired)
				{
					if (!solarSchoolQuestPresentationState.FirstShowCompleted)
					{
						list.Add(solarSchoolQuestPresentationState.QuestId);
					}
					if (solarSchoolQuestPresentationState.IsUnlocked && solarSchoolQuestPresentationState.InShowTime && !solarSchoolQuestPresentationState.FirstUnlockCompleted)
					{
						list2.Add(solarSchoolQuestPresentationState.QuestId);
					}
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>(list);
		List<SolarSchoolQuestLinePlan> list3 = new List<SolarSchoolQuestLinePlan>();
		foreach (SolarSchoolQuestColumnData column2 in columns)
		{
			foreach (SolarSchoolQuestArrowItemData arrow2 in column2.ArrowList)
			{
				ESolarSchoolQuestLineMask eSolarSchoolQuestLineMask = ESolarSchoolQuestLineMask.None;
				ESolarSchoolQuestLineMask eSolarSchoolQuestLineMask2 = ESolarSchoolQuestLineMask.None;
				foreach (SolarSchoolQuestEdgeData edge in arrow2.Edges)
				{
					if (hashSet.Contains(arrow2.QuestId) || hashSet.Contains(edge.ChildQuestId))
					{
						eSolarSchoolQuestLineMask2 |= edge.Direction;
					}
					else
					{
						eSolarSchoolQuestLineMask |= edge.Direction;
					}
				}
				eSolarSchoolQuestLineMask2 &= ~eSolarSchoolQuestLineMask;
				list3.Add(new SolarSchoolQuestLinePlan(arrow2.QuestId, eSolarSchoolQuestLineMask, eSolarSchoolQuestLineMask2));
			}
		}
		return new SolarSchoolQuestPresentationPlan(list.ToArray(), list2.ToArray(), list3.ToArray());
	}
}
