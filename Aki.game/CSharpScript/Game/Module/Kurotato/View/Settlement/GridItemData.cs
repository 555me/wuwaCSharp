namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class GridItemData : MultiTemplateGridDataBase<GridItemCellData, GridItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override GridItem CreateProxy()
	{
		return new GridItem();
	}
}
