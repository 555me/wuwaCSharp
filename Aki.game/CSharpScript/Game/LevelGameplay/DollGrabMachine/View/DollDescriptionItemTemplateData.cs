namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollDescriptionItemTemplateData : MultiTemplateGridDataBase<IDollDescriptionItemData, DollDescriptionItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override DollDescriptionItem CreateProxy()
	{
		return new DollDescriptionItem();
	}
}
