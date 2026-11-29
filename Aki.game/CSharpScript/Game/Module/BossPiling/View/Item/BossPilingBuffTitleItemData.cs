namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingBuffTitleItemData : MultiTemplateGridDataBase<int, BossPilingBuffTitleItem>
{
	public BossPilingBuffTitleItemData(int data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override BossPilingBuffTitleItem CreateProxy()
	{
		return new BossPilingBuffTitleItem();
	}
}
