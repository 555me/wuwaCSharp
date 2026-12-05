using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteRingInfo
{
	public int CurrentArrowStayRelativeValidAreaIndex = -1;

	public int CurrentArrowStayCellIndex;

	public List<RingArea> ValidAreas = new List<RingArea>();

	private Dictionary<int, ContinuousRingArea> QteAreas = new Dictionary<int, ContinuousRingArea>();

	private Dictionary<int, ContinuousRingArea> PerfectAreas = new Dictionary<int, ContinuousRingArea>();

	public bool IsWholeRing = true;

	public EArrowDirection ArrowDirection { get; set; }

	public FishingQteRingInfo(EArrowDirection arrowDirection)
	{
		ArrowDirection = arrowDirection;
	}

	public void Clear()
	{
		ValidAreas.Clear();
		QteAreas.Clear();
	}

	public List<RingArea> GetValidAreas()
	{
		return ValidAreas;
	}

	public void AddValidArea(int startCellIndex, int endCellIndex)
	{
		ValidAreas.Add(new RingArea(startCellIndex, endCellIndex, ArrowDirection));
	}

	public void ClearValidAreas()
	{
		ValidAreas.Clear();
	}

	public Dictionary<int, ContinuousRingArea> GetQteAreas()
	{
		return QteAreas;
	}

	public ContinuousRingArea? GetQteArea(int continuousIndex)
	{
		if (QteAreas.TryGetValue(continuousIndex, out ContinuousRingArea value))
		{
			return value;
		}
		return null;
	}

	public void AddQteArea(int continuousIndex, int startCellIndex, int endCellIndex)
	{
		QteAreas[continuousIndex] = new ContinuousRingArea(continuousIndex, startCellIndex, endCellIndex, ArrowDirection);
	}

	public void RemoveQteArea(int continuousIndex)
	{
		QteAreas.Remove(continuousIndex);
	}

	public Dictionary<int, ContinuousRingArea> GetPerfectAreas()
	{
		return PerfectAreas;
	}

	public ContinuousRingArea? GetPerfectArea(int continuousIndex)
	{
		if (PerfectAreas.TryGetValue(continuousIndex, out ContinuousRingArea value))
		{
			return value;
		}
		return null;
	}

	public void AddPerfectArea(int continuousIndex, int startCellIndex, int endCellIndex)
	{
		PerfectAreas[continuousIndex] = new ContinuousRingArea(continuousIndex, startCellIndex, endCellIndex, ArrowDirection);
	}

	public void RemovePerfectArea(int continuousIndex)
	{
		PerfectAreas.Remove(continuousIndex);
	}

	public ContinuousRingArea? CheckInArea(Dictionary<int, ContinuousRingArea> areas, int currentArrowStayCellIndex)
	{
		foreach (KeyValuePair<int, ContinuousRingArea> area in areas)
		{
			ContinuousRingArea value = area.Value;
			int startCellIndex = value.StartCellIndex;
			int endCellIndex = value.EndCellIndex;
			if (endCellIndex >= startCellIndex)
			{
				if (currentArrowStayCellIndex >= startCellIndex && currentArrowStayCellIndex <= endCellIndex)
				{
					return value;
				}
				continue;
			}
			bool num = currentArrowStayCellIndex >= startCellIndex && currentArrowStayCellIndex <= 36;
			bool flag = currentArrowStayCellIndex >= 1 && currentArrowStayCellIndex <= endCellIndex;
			if (num | flag)
			{
				return value;
			}
		}
		return null;
	}

	public void EnterNextValidArea()
	{
		int count = ValidAreas.Count;
		if (count != 0)
		{
			switch (ArrowDirection)
			{
			case EArrowDirection.Clockwise:
				CurrentArrowStayRelativeValidAreaIndex++;
				break;
			case EArrowDirection.Anticlockwise:
				CurrentArrowStayRelativeValidAreaIndex--;
				break;
			}
			if (CurrentArrowStayRelativeValidAreaIndex >= count)
			{
				CurrentArrowStayRelativeValidAreaIndex = 0;
			}
			else if (CurrentArrowStayRelativeValidAreaIndex < 0)
			{
				CurrentArrowStayRelativeValidAreaIndex = count - 1;
			}
			EventSystem.Instance.Emit(EEventName.OnFishingQteAreaChange, CurrentArrowStayRelativeValidAreaIndex);
		}
	}

	public void OnArrowDirectionReverse()
	{
		switch (ArrowDirection)
		{
		case EArrowDirection.Clockwise:
			ArrowDirection = EArrowDirection.Anticlockwise;
			break;
		case EArrowDirection.Anticlockwise:
			ArrowDirection = EArrowDirection.Clockwise;
			break;
		}
		foreach (RingArea validArea in ValidAreas)
		{
			validArea.OnArrowDirectionReverse();
		}
		foreach (KeyValuePair<int, ContinuousRingArea> qteArea in QteAreas)
		{
			qteArea.Value.OnArrowDirectionReverse();
		}
	}
}
