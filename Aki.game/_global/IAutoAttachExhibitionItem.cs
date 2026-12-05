public interface IAutoAttachExhibitionItem
{
	void OnSelect();

	void OnUnSelect();

	void SetData(object param);

	void RefreshItem(int showItemIndex);

	void OnMoveItem(float offset);

	void OnChangeDirection(int direction);

	void SetShowItemIndex(int showIndex);

	int GetShowItemIndex();

	void SetAttachItem(AutoAttachExhibitionItem item);

	AutoAttachExhibitionItem? GetAttachItem();

	void Clear();
}
