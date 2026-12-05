using System;
using Aki.Config;
using CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestRewardItemGrid : SmallItemGrid
{
	private int ShowItemId;

	public void Refresh(int showItemId, int count)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		ShowItemId = showItemId;
		Nullable item = SolarSchoolConfig.Instance.GetItem(showItemId);
		if (item.HasValue)
		{
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid();
			SolarSchoolItem value = item.Value;
			propSmallItemGrid.IconPath = value.Icon;
			propSmallItemGrid.IsQualityHidden = true;
			propSmallItemGrid.BottomText = ((count > 0) ? $"{count}" : "");
			PropSmallItemGrid parameters = propSmallItemGrid;
			Apply(parameters);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		if (ShowItemId > 0)
		{
			SolarSchoolUtils.ShowItemDetailPopup(ShowItemId);
		}
	}
}
