namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardViewModel : DockyardViewModelBase
{
	public override DockyardTrawlBackpackPanelModel BackpackPanelModel { get; } = new DockyardTrawlBackpackPanelModel();

	public override DockyardTrawlListPanelModel ListPanelModel { get; } = new DockyardTrawlListPanelModel();
}
