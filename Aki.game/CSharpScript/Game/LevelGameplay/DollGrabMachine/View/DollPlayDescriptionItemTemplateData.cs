namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollPlayDescriptionItemTemplateData : MultiTemplateGridDataBase<IDollDescriptionItemData, DollPlayDescriptionItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override DollPlayDescriptionItem CreateProxy()
	{
		return new DollPlayDescriptionItem();
	}
}
