using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class BigStuffedGameInfo
{
	private readonly Dictionary<int, BigStuffedRingInfo> RingInfosMap = new Dictionary<int, BigStuffedRingInfo>();

	private readonly List<BigStuffedRingInfo> RingInfosArr = new List<BigStuffedRingInfo>();

	public int CurrentArrowStayTotalIndex = -1;

	public int CurrentArrowStayRingId = -1;

	public int CurrentArrowStayRelativeValidAreaIndex = -1;

	public int CurrentArrowStayCellIndex;

	public BigStuffedRingInfo AddRingInfo(int id, EArrowDirection arrowDirection)
	{
		BigStuffedRingInfo bigStuffedRingInfo = new BigStuffedRingInfo(id, arrowDirection);
		RingInfosMap[id] = bigStuffedRingInfo;
		RingInfosArr.Add(bigStuffedRingInfo);
		return bigStuffedRingInfo;
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, BigStuffedRingInfo> item in RingInfosMap)
		{
			item.Value.Clear();
		}
		RingInfosMap.Clear();
		RingInfosArr.Clear();
		CurrentArrowStayTotalIndex = -1;
		CurrentArrowStayRingId = -1;
		CurrentArrowStayRelativeValidAreaIndex = -1;
		CurrentArrowStayCellIndex = 0;
	}

	public BigStuffedRingInfo? GetRingInfo(int id)
	{
		if (RingInfosMap.TryGetValue(id, out BigStuffedRingInfo value))
		{
			return value;
		}
		return null;
	}

	public void UpdateCurrentArrowStayInfo()
	{
		if (RingInfosArr.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (BigStuffedRingInfo item in RingInfosArr)
		{
			num += item.ValidAreas.Count;
			if (CurrentArrowStayTotalIndex < num)
			{
				CurrentArrowStayRingId = item.RingId;
				CurrentArrowStayRelativeValidAreaIndex = CurrentArrowStayTotalIndex - num2;
				break;
			}
			num2 = num;
		}
	}

	public int GetValidAreaNum()
	{
		int num = 0;
		foreach (BigStuffedRingInfo item in RingInfosArr)
		{
			num += item.ValidAreas.Count;
		}
		return num;
	}

	public void OnArrowDirectionReverse()
	{
		foreach (BigStuffedRingInfo item in RingInfosArr)
		{
			item.OnArrowDirectionReverse();
		}
	}
}
