namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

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
