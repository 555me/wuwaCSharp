namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardShopBackpackPanelModel : DockyardBackpackPanelModelBase
{
	public override bool IsAllSellOpen { get; set; } = true;

	public override bool IsDeleteOpen { get; set; }

	public override bool GetIsTrawlOpen()
	{
		if (FishingModel.Instance.IsInDock)
		{
			return DockyardModel.Instance.IsTrawlOpen;
		}
		return false;
	}

	public override bool GetIsBackToWareHouseOpen()
	{
		return false;
	}
}
