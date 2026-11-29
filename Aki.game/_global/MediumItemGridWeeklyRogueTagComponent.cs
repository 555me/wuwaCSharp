public class MediumItemGridWeeklyRogueTagComponent : MediumItemGridVisibleComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemTagDescript";
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
