namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractBackpackPanelModel : DockyardBackpackPanelModelBase
{
	protected DockyardInteractPanelModel InteractPanelModel;

	public int ConfigId;

	public void RegisterInteractPanel(DockyardInteractPanelModel interactPanel)
	{
		InteractPanelModel = interactPanel;
	}

	public override bool IsQuickSellOpen()
	{
		return false;
	}

	public override bool GetIsBackToWareHouseOpen()
	{
		return false;
	}

	public void ShowScrollingTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_CantPutDown");
	}
}
