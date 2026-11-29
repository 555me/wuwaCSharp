public class MediumItemGridTemplateIconComponent : MediumItemGridComponent
{
	protected override string GetResourceId()
	{
		return "UiItem_TemplateIcon";
	}

	protected override void OnRefresh(object? data)
	{
		if (data is bool active)
		{
			SetActive(active);
		}
	}
}
