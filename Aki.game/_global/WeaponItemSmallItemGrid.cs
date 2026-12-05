public class WeaponItemSmallItemGrid : LoopScrollSmallItemGrid<WeaponDataBase>
{
	protected override void OnRefresh(WeaponDataBase data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(WeaponDataBase data)
	{
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = data.GetItemId()
		};
		Apply(parameters);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
