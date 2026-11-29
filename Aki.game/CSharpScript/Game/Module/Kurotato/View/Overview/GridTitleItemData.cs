namespace CSharpScript.Game.Module.Kurotato.View.Overview;

internal class GridTitleItemData : MultiTemplateGridDataBase<GridTitleItemDataInner, GridTitleItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override GridTitleItem CreateProxy()
	{
		return new GridTitleItem();
	}
}
