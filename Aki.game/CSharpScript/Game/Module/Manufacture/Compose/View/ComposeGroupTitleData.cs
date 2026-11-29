namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeGroupTitleData : MultiTemplateGridDataBase<ComposeGroupTitleData_Data, ComposeGroupTitleItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override ComposeGroupTitleItem CreateProxy()
	{
		return new ComposeGroupTitleItem();
	}
}
