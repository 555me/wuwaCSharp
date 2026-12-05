public class MotorcycleDiyEditPartTabItem : MotorcycleDiyPartTabItem
{
	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		base.OnRefresh(data, isSelected, gridIndex);
		SetPreviewRedDotVisible(isVisible: false);
	}
}
