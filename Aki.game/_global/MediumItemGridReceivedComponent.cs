public class MediumItemGridReceivedComponent : MediumItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemReceived";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
