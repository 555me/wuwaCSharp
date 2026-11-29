using System.Collections.Generic;

public interface IHonamiStoryGridItemData
{
	int GetIncId();

	int GetPosition();

	int GetGridHeight();

	int GetGridWidth();

	int GetRow();

	int GetColumn();

	List<int> GetGridFillPositionList();
}
