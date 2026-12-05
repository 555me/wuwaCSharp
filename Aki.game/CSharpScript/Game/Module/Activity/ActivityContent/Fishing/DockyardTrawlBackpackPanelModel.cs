namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardTrawlBackpackPanelModel : DockyardBackpackPanelModelBase
{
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
		return ViewModel?.IsTrawlInteractive() ?? false;
	}
}
