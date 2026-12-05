using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class BigStuffedRingInfo
{
	public readonly int RingId;

	public EArrowDirection ArrowDirection;

	public readonly List<Area> ValidAreas = new List<Area>();

	private readonly Dictionary<int, ContinuousArea> GoodAreas = new Dictionary<int, ContinuousArea>();

	private readonly Dictionary<int, ContinuousArea> PerfectAreas = new Dictionary<int, ContinuousArea>();

	private readonly Dictionary<int, ContinuousArea> BonusAreas = new Dictionary<int, ContinuousArea>();

	public BigStuffedRingInfo(int RingId, EArrowDirection ArrowDirection)
	{
		this.RingId = RingId;
		this.ArrowDirection = ArrowDirection;
	}

	public void Clear()
	{
		ValidAreas.Clear();
		GoodAreas.Clear();
		PerfectAreas.Clear();
		BonusAreas.Clear();
	}

	public List<Area> GetValidAreas()
	{
		return ValidAreas;
	}

	public void AddValidArea(int startCellIndex, int endCellIndex)
	{
		ValidAreas.Add(new Area(startCellIndex, endCellIndex, ArrowDirection));
	}

	public void ClearValidAreas()
	{
		ValidAreas.Clear();
	}

	public Dictionary<int, ContinuousArea> GetGoodAreas()
	{
		return GoodAreas;
	}

	public ContinuousArea? GetGoodArea(int continuousIndex)
	{
		if (GoodAreas.TryGetValue(continuousIndex, out ContinuousArea value))
		{
			return value;
		}
		return null;
	}

	public void AddGoodArea(int continuousIndex, int startCellIndex, int endCellIndex)
	{
		GoodAreas[continuousIndex] = new ContinuousArea(continuousIndex, startCellIndex, endCellIndex, ArrowDirection);
	}

	public void RemoveGoodArea(int continuousIndex)
	{
		GoodAreas.Remove(continuousIndex);
	}

	public Dictionary<int, ContinuousArea> GetPerfectAreas()
	{
		return PerfectAreas;
	}

	public void AddPerfectArea(int continuousIndex, int startCellIndex, int endCellIndex)
	{
		PerfectAreas[continuousIndex] = new ContinuousArea(continuousIndex, startCellIndex, endCellIndex, ArrowDirection);
	}

	public void RemovePerfectArea(int continuousIndex)
	{
		PerfectAreas.Remove(continuousIndex);
	}

	public Dictionary<int, ContinuousArea> GetBonusAreas()
	{
		return BonusAreas;
	}

	public void AddBonusArea(int continuousIndex, int startCellIndex, int endCellIndex)
	{
		BonusAreas[continuousIndex] = new ContinuousArea(continuousIndex, startCellIndex, endCellIndex, ArrowDirection);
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
		foreach (Area validArea in ValidAreas)
		{
			validArea.OnArrowDirectionReverse();
		}
		foreach (KeyValuePair<int, ContinuousArea> goodArea in GoodAreas)
		{
			goodArea.Value.OnArrowDirectionReverse();
		}
		foreach (KeyValuePair<int, ContinuousArea> perfectArea in PerfectAreas)
		{
			perfectArea.Value.OnArrowDirectionReverse();
		}
		foreach (KeyValuePair<int, ContinuousArea> bonusArea in BonusAreas)
		{
			bonusArea.Value.OnArrowDirectionReverse();
		}
	}
}
