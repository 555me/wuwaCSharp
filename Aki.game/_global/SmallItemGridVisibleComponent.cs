public class SmallItemGridVisibleComponent : SmallItemGridComponent
{
	protected override void OnRefresh(object bVisible)
	{
		SetActive(bVisible as bool? == true);
	}
}
