public class MediumItemGridVisibleComponent : MediumItemGridComponent
{
	protected override void OnRefresh(object? data)
	{
		if (data is bool active)
		{
			SetActive(active);
		}
	}
}
