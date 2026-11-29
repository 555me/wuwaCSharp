public class MediumItemGridCurTagComponent : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_ItemTagCur";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is bool active)
		{
			SetActive(active);
		}
	}
}
