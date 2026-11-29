namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketRewardItemGrid : LoopScrollSmallItemGrid<SolarSchoolScratchTicketRewardShow>
{
	private SolarSchoolScratchTicketRewardShow data;

	protected override void OnRefresh(SolarSchoolScratchTicketRewardShow data, bool isSelected, int gridIndex)
	{
		this.data = data;
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetIconByPath(data.IconPath);
		}
		SetBottomText(data.Count.ToString());
		SetBottomTextVisible(bVisible: true);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		if (data.RewardType == ESolarSchoolRewardType.Item)
		{
			SolarSchoolUtils.ShowItemDetailPopup(data.TargetId, data.Count);
		}
	}
}
