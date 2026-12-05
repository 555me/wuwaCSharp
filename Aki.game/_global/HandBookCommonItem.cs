public class HandBookCommonItem : LoopScrollSmallItemGrid<HandBookCommonItemData>
{
	protected HandBookCommonItemData? HandBookCommonItemData;

	protected override void OnRefresh(HandBookCommonItemData data, bool isSelected, int gridIndex)
	{
		HandBookCommonItemData = data;
		bool isLock = data.IsLock;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			IsNotFoundVisible = isLock,
			IsNewVisible = data.IsNew,
			IconPath = (isLock ? null : data.Icon),
			QualityId = ((!isLock) ? data.QualityId : 0)
		};
		Apply(parameters);
	}

	public HandBookCommonItemData? GetData()
	{
		return HandBookCommonItemData;
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}
}
