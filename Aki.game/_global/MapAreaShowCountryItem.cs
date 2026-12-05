public class MapAreaShowCountryItem : CommonTabItem
{
	protected override void OnRefresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		UpdateTabIcon(data.Data?.GetIcon() ?? "");
		UpdateRedDot(data.Data?.GetTitleData());
	}

	private void UpdateRedDot(CommonTabTitleData? titleData = null)
	{
		object obj;
		if (titleData == null)
		{
			obj = null;
		}
		else
		{
			object[] args = titleData.Args;
			obj = ((args != null) ? args[0] : null);
		}
		bool redDotState = (obj as ExploreCountryData)?.HasCanTakeStageReward() ?? false;
		SetRedDotState(redDotState);
	}
}
