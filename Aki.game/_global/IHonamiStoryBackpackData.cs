using System.Collections.Generic;

public interface IHonamiStoryBackpackData
{
	int GetCapacity();

	int GetWidthCount();

	int GetHeightCount();

	int GetCellWidth();

	int GetCellHeight();

	int GetCellHorizontalInterval();

	int GetCellVerticalInterval();

	List<HonamiStoryItemDataBase> GetItemDataList();
}
