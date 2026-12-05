public class MediumItemGridBranchUpgradeComponent : MediumItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_UpgradeTriangle";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
