namespace CSharpScript.Game.Module.Kurotato.View.Overview;

internal class OverviewEmptyGridData : MultiTemplateGridDataBase<int, EmptyGrid>
{
	public override int GetTemplateIndex()
	{
		return 2;
	}

	public override EmptyGrid CreateProxy()
	{
		return new EmptyGrid();
	}
}
