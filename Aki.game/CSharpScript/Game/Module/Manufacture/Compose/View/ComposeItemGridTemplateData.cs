namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeItemGridTemplateData : MultiTemplateGridDataBase<ComposeItemGridData, ComposeItemGridProxy>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override ComposeItemGridProxy CreateProxy()
	{
		return new ComposeItemGridProxy();
	}
}
